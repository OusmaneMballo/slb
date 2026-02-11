import "jest-preset-angular/setup-jest";
import "jest-canvas-mock";

import { getTestBed } from "@angular/core/testing";
import {
  BrowserDynamicTestingModule,
  platformBrowserDynamicTesting,
} from "@angular/platform-browser-dynamic/testing";
import { TextDecoder, TextEncoder } from "util";

getTestBed().resetTestEnvironment();

getTestBed().initTestEnvironment(
  BrowserDynamicTestingModule,
  platformBrowserDynamicTesting(),
  { teardown: { destroyAfterEach: false } },
);

/*
 * workaround for problem described here:
 * https://github.com/inrupt/solid-client-authn-js/issues/1676
 */
global.TextEncoder = TextEncoder;
global.TextDecoder = TextDecoder;

// mock ResizeObserver
window.ResizeObserver =
  window.ResizeObserver ||
  jest.fn().mockImplementation(() => ({
    disconnect: jest.fn(),
    observe: jest.fn(),
    unobserve: jest.fn(),
  }));
