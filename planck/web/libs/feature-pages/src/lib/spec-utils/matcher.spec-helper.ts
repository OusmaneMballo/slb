import isEqual from "lodash/isEqual";

// TODO 05-Mar-2020 - Pavel Hiletsich: this does the same thing as the matcher in root. replace usages and remove

function stringify(x: any): string {
  return JSON.stringify(x, (_, value) => {
    if (Array.isArray(value)) {
      return `[${value.map((i) => `\n\t${stringify(i)}`)}\n]`;
    }

    return value;
  })
    .replace(/\\"/g, "\"")
    .replace(/\\t/g, "\t")
    .replace(/\\n/g, "\n");
}

function deleteErrorNotificationStack(marble: any): any {
  const { notification } = marble;
  if (notification) {
    const { kind, exception } = notification;
    if (kind === "E" && exception instanceof Error) {
      notification.exception = {
        name: exception.name,
        message: exception.message,
      };
    }
  }

  return marble;
}

/**
 * Function to be used in {@link TestScheduler} as assertion function to compare expected and actual value, using deep equality comparison.
 *
 * @example
 *
 *      const testScheduler: TestScheduler = new TestScheduler(assertDeepEqual);
 *      testScheduler.run((helpers) => {
 *                   ...
 *                });
 *
 * @param actual value
 * @param expected value
 */
export function assertDeepEqual(actual: any, expected: any): void {
  if (Array.isArray(actual) && Array.isArray(expected)) {
    actual = actual.map(deleteErrorNotificationStack);
    expected = expected.map(deleteErrorNotificationStack);
    const passed: any = isEqual(actual, expected);
    if (passed) {
      expect(true).toBeTruthy();
      return;
    }

    let message = "\nExpected \n";
    actual.forEach((x: any) => (message += `\t${stringify(x)}\n`));

    message += "\t\nto deep equal \n";
    expected.forEach((x: any) => (message += `\t${stringify(x)}\n`));

    fail(message);
  } else {
    expect(actual).toEqual(expected);
  }
}
