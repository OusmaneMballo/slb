import type { Config } from "jest";

import preset from "../../jest.preset";

const config: Config = {
  ...preset,
  displayName: "slb-acquisition-modbus",
  coverageDirectory: "<rootDir>/../../coverage/apps/modbus",
};

export default config;
