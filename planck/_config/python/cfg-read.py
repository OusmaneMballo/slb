import configparser
import argparse
import sys


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument('-s', '--section', default='metadata', help='Configuration section')
    parser.add_argument('variable', help='Configuration variable')
    args = parser.parse_args()

    config = configparser.ConfigParser()
    config.read('setup.cfg')
    print(config[args.section][args.variable])


if __name__ == "__main__":
    sys.exit(main())
