import argparse
from io import StringIO
import sys

from pylint.lint import Run


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument('-o', '--output', help='Output file')
    parser.add_argument('package', help='Python package')
    args = parser.parse_args()

    stdout = sys.stdout
    output = StringIO()
    sys.stdout = output

    try:
        results = Run([args.package], exit=False)
        if results.linter.stats:
            score = results.linter.stats.global_note
            sys.stdout = stdout
            print(score)
            if args.output:
                with open(args.output, 'wt') as file:
                    file.write(output.getvalue())
            return 0

        sys.stderr.write('ERROR: No pylint score')
    except Exception as error:
        sys.stderr.write(str(error))

    return 1

if __name__ == "__main__":
    sys.exit(main())
