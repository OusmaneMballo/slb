export default {
  displayName: 'fuse-web-app',
  preset: 'jest-preset-angular',
  setupFiles: ['<rootDir>/jest-mocks.ts'],
  transformIgnorePatterns: [
    'node_modules/(?!(d3|d3-.+|delaunator|internmap|robust-predicates|lodash-es|@int)/)(?!.*\\.mjs$)',
  ],
  setupFilesAfterEnv: ['<rootDir>/jest.setup.ts'],
  collectCoverage: true,
  maxWorkers: '100%',
  collectCoverageFrom: ['src/**/*.ts'],
  coverageReporters: [
    'cobertura',
    ['lcovonly', { file: 'coverageReporter/coverage.lcov' }],
  ],
  reporters: [
    'default',
    [
      'jest-trx-results-processor',
      {
        outputFile: './_w/ut/tfsReporter/testresult.trx',
      },
    ],
    [
      'jest-sonar',
      {
        outputDirectory: '<rootDir>/_w/ut/sonarQubeUnitReporter',
        outputName: 'sonar_report.xml',
      },
    ],
  ],
  // Has to be here to make CI scripts happy:
  coverageDirectory: '<rootDir>/_w/ut',

  modulePaths: ['<rootDir>'],
};
