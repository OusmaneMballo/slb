import os
from os import path
import argparse
import subprocess
import json


def deploy_package(url, feed, username, password, deploy_folder, service, pre_release):
    key = '{}:{}'.format(username, password)

    if pre_release == '-':
        source = '{}/api/nuget/{}/{}'.format(url.strip('/'), feed, service)
    else:
        source = '{}/api/nuget/{}/{}/misc'.format(url.strip('/'), feed, service)

    [subprocess.Popen(['nuget', 'push', path.join(deploy_folder, package), '-Source', source, '-ApiKey', key]) for package in os.listdir(deploy_folder) if package.lower().endswith('.nupkg')]


def get_info(info_path):
    with open(info_path, 'r') as info_file:
        return json.load(info_file)


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument('-a', type=str, help="Artifactory url", required=True)
    parser.add_argument('-u', type=str, help="Username", required=True)
    parser.add_argument('-p', type=str, help="Password", required=True)
    parser.add_argument('-f', type=str, help="Feed", required=True)
    parser.add_argument('-pre', type=str, help="Pre-release", required=True)
    parser.add_argument('-c', type=str, help="Component path", required=True)
    args = parser.parse_args()

    if not path.isdir(args.c):
        print('ERROR: Component folder {} does not exist'.format(args.c))
        exit(-1)

    info_path = path.abspath(path.join(args.c, 'info.json'))
    if not path.isfile(info_path):
        print('ERROR: {} does not exist'.format(info_path))
        exit(-1)

    info = get_info(info_path)
    if 'serviceName' not in info:
        print('ERROR: info.json does not contain service name')
        exit(-1)

    deploy_folder = path.abspath(path.join(args.c, 'deploy'))
    if not path.isdir(deploy_folder):
        print('ERROR: Deploy folder {} does not exist'.format(deploy_folder))
        sys.exit(-1)

    deploy_package(args.a, args.f, args.u, args.p, deploy_folder, info['serviceName'], args.pre)
