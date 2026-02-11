import argparse
import os
import shutil
import sys
import tempfile
from datetime import datetime, timezone
from pathlib import Path
from typing import Optional

import requests
from requests.auth import HTTPBasicAuth
from dateutil import parser as datetime_parser


def download_if_newer(url: str, file_path: Path, username: Optional[str] = None, password: Optional[str] = None) -> None:
    headers = {}
    file_path.parent.mkdir(parents=True, exist_ok=True)
    if file_path.is_file():
        last_modified = datetime.fromtimestamp(file_path.stat().st_mtime, tz=timezone.utc)
        headers['If-Modified-Since'] = last_modified.strftime('%a, %d %b %Y %H:%M:%S GMT')
        print('Checking for newer version of {}... '.format(file_path.name), end='')

    auth = HTTPBasicAuth(username, password) if username and password else None
    response = requests.get(url, headers=headers, stream=True, auth=auth)
    response.raise_for_status()
    if response.status_code == 304:
        print('not available')
        return

    if file_path.is_file():
        print('available')

    try:
        print('Downloading {}... '.format(file_path.name), end='')
        with tempfile.NamedTemporaryFile(delete=False, dir=str(file_path.parent)) as temp_file:
            shutil.copyfileobj(response.raw, temp_file)
        print('done')
    except OSError:
        print('error')
        os.remove(temp_file.name)
        raise

    os.replace(temp_file.name, str(file_path))
    if 'last-modified' in response.headers:
        last_modified = datetime_parser.parse(response.headers['last-modified'])
        os.utime(str(file_path), (last_modified.timestamp(), last_modified.timestamp()))


def main() -> int:
    parser = argparse.ArgumentParser()
    required = parser.add_argument_group('required arguments')
    required.add_argument('-u', dest='url', metavar='<url>', required=True, help='URL of file')
    required.add_argument('-f', dest='file_path', metavar='<file>', required=True, help='Full path of file to save')
    required.add_argument('-n', dest='username', metavar='<user>', help='User name', default=None)
    required.add_argument('-p', dest='password', metavar='<password>', help='Password', default=None)
    args = parser.parse_args()
    try:
        download_if_newer(args.url, Path(args.file_path), args.username, args.password)
    except OSError as error:
        sys.stderr.write('ERROR: {}'.format(error))
        return 1

    return 0


if __name__ == "__main__":
    sys.exit(main())
