import { Observable } from "rxjs";
// eslint-disable-next-line rxjs/no-internal
import { observableToBeFn } from "rxjs/internal/testing/TestScheduler";
import { TestScheduler as RxTestScheduler } from "rxjs/testing";

import { assertDeepEqual } from "./matcher.spec-helper";

const defaultMarble = "1s !";

/**
 * Extended TestScheduler. Calling helpers.expectObservable the second parameter will be added '1s !' with unsubscription after 1 second.
 * Pass another interval for unsubscription if needed. If '!' will not be added to the string it will be added by default.
 */
export class TestScheduler extends RxTestScheduler {
  constructor(
    assertionFunction: (
      actual: any,
      expected: any,
    ) => boolean | void = assertDeepEqual,
  ) {
    super(assertionFunction);
  }

  /**
   * Adds unsubscription to marble string if not provided and calls original expectObservable method
   *
   * @param observable - observable to be expected
   * @optional @param subscriptionMarbles - marbles string
   */
  public expectObservable(
    observable: Observable<any>,
    subscriptionMarbles: string = defaultMarble,
  ): {
    toBe: observableToBeFn;
    toEqual: (other: Observable<any>) => void;
  } {
    if (subscriptionMarbles.indexOf("!") === -1) {
      subscriptionMarbles = `${subscriptionMarbles} !`;
    }

    return super.expectObservable(observable, subscriptionMarbles);
  }
}
