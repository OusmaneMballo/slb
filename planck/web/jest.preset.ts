import type { Config } from "jest";
import path from "path";
const rootDir = path.resolve(__dirname);

const config: Config = {
    // Remove globalSetup for Angular16
    globalSetup: "jest-preset-angular/global-setup",
    preset: "jest-preset-angular",
    setupFilesAfterEnv: ["<rootDir>/src/jest.setup.ts"],
    collectCoverage: true,
    coverageReporters: ["html", "text-summary", "lcov"],
    moduleNameMapper: {
        "^d3-(.*)$": path.join(rootDir, "node_modules/d3-$1/dist/d3-$1"),
        "^d3$": path.join(rootDir, "node_modules/d3/dist/d3"),
        "@slb-planck/modbus": path.join(rootDir, "libs/modbus/src/public-api.ts")
    },
    transformIgnorePatterns: ["node_modules/(?!(flat/|@int/|.*\\.mjs$))"],
};

export default config;
