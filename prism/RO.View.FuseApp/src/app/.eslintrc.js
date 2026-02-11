/* eslint-disable import/no-commonjs */
module.exports = {
  extends: ['../../.eslintrc.js'],
  overrides: [
    {
      files: ['*.ts'],
      parserOptions: {
        project: 'tsconfig.lint.json',
        sourceType: 'module',
      },
    },
  ],
};
