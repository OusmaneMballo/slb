module.exports = {
  root: true,
  env: {
      browser: true,
      es6: true,
      node: true,
      jasmine: true,
  },
  extends: [
      "eslint:recommended",
      "plugin:jasmine/recommended",
      "plugin:@typescript-eslint/eslint-recommended",
      "plugin:@typescript-eslint/recommended",
      "plugin:prettier/recommended",
  ],
  parser: "@typescript-eslint/parser",
  plugins: ["@angular-eslint", "import", "jasmine", "no-null", "rxjs", "@typescript-eslint", "unused-imports", "prettier"],
  rules: {
      "prettier/prettier": [
          "warn",
          {
              endOfLine: "auto",
          },
      ],
      "@typescript-eslint/no-inferrable-types": "off",
      "@angular-eslint/component-class-suffix": "error",
      "@angular-eslint/no-host-metadata-property": "error",
      "@angular-eslint/no-inputs-metadata-property": "error",
      "@angular-eslint/no-output-on-prefix": "warn",
      "@angular-eslint/no-outputs-metadata-property": "error",
      "@angular-eslint/use-lifecycle-interface": "error",
      "@angular-eslint/use-pipe-transform-interface": "warn",
      "array-bracket-spacing": "error",
      "array-callback-return": "error",

      /*
       * Conflicts with prettier https://github.com/prettier/eslint-config-prettier#arrow-body-style-and-prefer-arrow-callback
       * "arrow-body-style": ["error", "as-needed"],
       * "prefer-arrow-callback": "error",
       */
      "arrow-parens": ["error", "always"],
      "comma-dangle": ["error", "always-multiline"],
      "comma-style": "error",
      "consistent-this": ["error", "no-this-ref"],

      /*
       * Commented to avoid prettier config conflicts
       * "curly": ["error", "multi"],
       */
      "default-param-last": "error",
      "dot-location": ["error", "property"],
      "dot-notation": "error",
      "eol-last": "error",
      eqeqeq: "error",
      "func-style": [
          "error",
          "declaration",
          {
              allowArrowFunctions: true,
          },
      ],
      "id-blacklist": ["error", "arguments"],
      "id-length": [
          "warn",
          {
              exceptions: ["_", "a", "b", "c", "d", "e", "f", "g", "h", "i", "n", "m", "r", "p", "s", "t", "v", "u", "w", "x", "y", "z"],
          },
      ],
      "import/first": "error",
      "import/newline-after-import": "error",
      "import/no-amd": "error",
      "import/no-commonjs": "error",
      "import/no-duplicates": "error",
      "import/no-mutable-exports": "error",
      "import/no-namespace": "off",

      // TODO Investigate issue with eslint failure: memory heap and removing of imports
      "import/order": [
          "off",
          {
              groups: [["builtin", "external"], "internal", ["sibling", "parent", "index"]],
              "newlines-between": "always",
              alphabetize: {
                  order: "asc",
                  caseInsensitive: true,
              },
          },
      ],
      "import/no-cycle": "error",
      "import/no-self-import": "error",
      "unused-imports/no-unused-imports-ts": "warn",
      "jasmine/no-focused-tests": "error",
      "jasmine/prefer-toHaveBeenCalledWith": 0,
      "jasmine/no-spec-dupes": 0,
      "@typescript-eslint/lines-around-comment": [
          "warn",
          {
              /*
               * List of rules aligned with prettier requirements
               * https://github.com/prettier/eslint-config-prettier#lines-around-comment
               */
              beforeBlockComment: true,
              beforeLineComment: true,

              allowInterfaceStart: true,
              allowInterfaceEnd: true,
              allowTypeStart: true,
              allowTypeEnd: true,
              allowEnumStart: true,
              allowEnumEnd: true,
              allowModuleStart: true,
              allowModuleEnd: true,

              allowBlockStart: true,
              allowBlockEnd: true,
              allowObjectStart: true,
              allowObjectEnd: true,
              allowArrayStart: true,
              allowArrayEnd: true,
              allowClassStart: true,
              allowClassEnd: true,
              ignorePattern: "^/",
          },
      ],
      "max-classes-per-file": "error",
      "max-len": [
          "error",
          {
              code: 140,
              ignoreTrailingComments: true,
              ignoreUrls: true,
              ignoreTemplateLiterals: true,
              ignoreComments: true,
              ignoreStrings: true,
          },
      ],
      "max-lines": [
          "error",
          {
              max: 500,
              skipComments: true,
              skipBlankLines: true,
          },
      ],
      "no-multiple-empty-lines": [
          "warn",
          {
              max: 2,
          },
      ],
      "no-empty-function": [
          "warn",
          {
              allow: ["methods", "constructors"],
          },
      ],
      "no-empty": ["warn", { allowEmptyCatch: true }],
      "max-lines-per-function": ["off", 75],
      "multiline-comment-style": ["warn", "starred-block"],
      "multiline-ternary": ["error", "always-multiline"],
      "newline-per-chained-call": "off",
      "no-array-constructor": "error",
      "no-case-declarations": "error",

      /*
       * Rule aligned with prettier
       * https://github.com/prettier/eslint-config-prettier#no-confusing-arrow
       */
      "no-confusing-arrow": ["warn", { allowParens: false }],
      "no-console": "off",
      "no-restricted-syntax": [
          "error",
          {
              selector: "CallExpression[callee.object.name='console'][callee.property.name!=/^(debug|warn|error|info|trace)$/]",
              message: "console.log use not a best practice, use methods by level",
          },
      ],
      "no-debugger": "error",
      "no-dupe-class-members": "error",
      "no-eval": "error",
      "no-global-assign": "error",
      "no-inline-comments": "error",
      "no-inner-declarations": "error",
      "no-mixed-spaces-and-tabs": "error",
      "no-multi-assign": "error",
      "no-multi-spaces": "error",
      "no-nested-ternary": "error",
      "no-new-func": "error",
      "no-new-object": "error",
      "no-new-wrappers": "error",
      "no-null/no-null": "off",
      "no-octal-escape": "warn",
      "no-param-reassign": "error",
      "no-prototype-builtins": "error",
      "no-tabs": "error",
      "no-underscore-dangle": "off",
      "no-unneeded-ternary": "error",
      "no-useless-computed-key": "error",
      "no-var": "error",
      "object-curly-newline": "off",
      "object-curly-spacing": ["error", "always"],
      "object-shorthand": "error",
      "one-var": ["error", "never"],
      "padded-blocks": [
          "error",
          {
              blocks: "never",
          },
      ],
      "padding-line-between-statements": [
          "error",
          {
              blankLine: "always",
              prev: "block-like",
              next: "*",
          },
      ],
      "prefer-destructuring": [
          "error",
          {
              VariableDeclarator: {
                  array: true,
                  object: true,
              },
              AssignmentExpression: {
                  array: false,
                  object: false,
              },
          },
      ],
      "@typescript-eslint/naming-convention": [
          "error",
          {
              selector: ["enumMember"],
              format: ["PascalCase"],
          },
      ],
      "@typescript-eslint/no-use-before-define": "off",
      "@typescript-eslint/no-useless-constructor": "error",
      "@typescript-eslint/consistent-type-assertions": [
          "error",
          {
              assertionStyle: "angle-bracket",
          },
      ],
      "@typescript-eslint/explicit-member-accessibility": [
          "error",
          {
              accessibility: "explicit",
              overrides: {
                  accessors: "explicit",
                  constructors: "no-public",
                  methods: "explicit",
                  properties: "explicit",
                  parameterProperties: "no-public",
              },
          },
      ],

      // TODO Fix member ordering in all files
      "@typescript-eslint/member-ordering": [
          "off",
          {
              default: [
                  // Index signature
                  "signature",
                  "call-signature",

                  "#private-static-get",

                  // Fields
                  "public-static-set",
                  "public-static-get",
                  "public-static-field",

                  "protected-static-set",
                  "protected-static-get",
                  "protected-static-field",

                  "private-static-set",
                  "private-static-get",
                  "private-static-field",

                  "#private-static-set",
                  "#private-static-get",
                  "#private-static-field",

                  "#private-static-method",

                  "static-initialization",
                  "static-set",
                  "static-get",

                  "private-decorated-set",
                  "private-decorated-get",
                  "private-instance-set",
                  "private-instance-get",
                  "private-decorated-field",
                  "private-instance-field",
                  "private-abstract-field",
                  "private-field",
                  "private-get",
                  "private-set",

                  "protected-decorated-set",
                  "protected-decorated-get",
                  "protected-instance-set",
                  "protected-instance-get",
                  "protected-decorated-field",
                  "protected-instance-field",

                  "protected-abstract-set",
                  "protected-abstract-get",
                  "protected-abstract-field",
                  "protected-field",
                  "protected-get",
                  "protected-set",

                  [
                      "public-decorated-set",
                      "public-decorated-get",
                      "public-instance-set",
                      "public-instance-get",
                      "public-decorated-field",
                      "public-instance-field",
                  ],

                  "public-abstract-get",
                  "public-abstract-set",
                  "public-abstract-field",

                  "decorated-field",
                  "public-get",
                  "public-set",
                  "public-field",
                  "static-field",
                  "instance-field",
                  "abstract-field",
                  "field",

                  "#private-instance-set",
                  "#private-instance-get",
                  "#private-instance-field",
                  "#private-set",
                  "#private-get",
                  "#private-field",

                  "abstract-set",
                  "abstract-get",

                  "decorated-set",
                  "decorated-get",

                  "instance-set",
                  "instance-get",

                  "set",
                  "get",

                  "public-constructor",
                  "protected-constructor",
                  "private-constructor",
                  "constructor",

                  "static-method",
                  "instance-method",
                  "abstract-method",
                  "method",
                  "decorated-method",

                  "public-static-method",
                  "public-decorated-method",
                  "public-instance-method",
                  "public-abstract-method",
                  "public-method",

                  "protected-static-method",
                  "protected-decorated-method",
                  "protected-instance-method",
                  "protected-abstract-method",
                  "protected-method",

                  "private-static-method",
                  "private-decorated-method",
                  "private-instance-method",
                  "private-method",

                  "#private-instance-method",
                  "#private-method",
              ],
          },
      ],
      "@typescript-eslint/ban-types": "off",
      "@typescript-eslint/no-explicit-any": "off",
      "@typescript-eslint/explicit-module-boundary-types": "off",
      "prefer-rest-params": "error",
      "prefer-spread": "error",
      "prefer-template": "error",
      "quote-props": ["error", "as-needed"],
      quotes: [
          "error",
          "single",
          {
              allowTemplateLiterals: true,
          },
      ],
      radix: "error",
      "rxjs/no-index": "error",
      "rxjs/no-exposed-subjects": "off",
      "rxjs/ban-observables": [
          "warn",
          {
              empty: "Use EMPTY",
              never: "Use NEVER",
          },
      ],
      "rxjs/ban-operators": [
          "warn",
          {
              combineLatest: "Use the static combineLatest",
              concat: "Use the static concat",
              merge: "Use the static merge",
              race: "Use the static race",
              zip: "Use the static zip",
          },
      ],
      "rxjs/no-internal": "error",
      semi: "error",
      "space-before-blocks": "error",
      "space-before-function-paren": [
          "error",
          {
              anonymous: "always",
              named: "never",
              asyncArrow: "always",
          },
      ],
      "space-in-parens": "error",
      "space-infix-ops": "error",
      "valid-typeof": "error",
      "@angular-eslint/directive-selector": ["warn", { type: "attribute", prefix: "sdo", style: "camelCase" }],
      "@angular-eslint/component-selector": ["warn", { type: ["attribute", "element"], prefix: "sdo", style: "kebab-case" }],
  },
  overrides: [
      {
          files: ["**/*.spec.ts"],
          rules: {
              "arrow-body-style": "off",
              "max-classes-per-file": "off",
              "@typescript-eslint/naming-convention": "off",
              "@angular-eslint/component-selector": "off",
              "@typescript-eslint/no-explicit-any": "off",
              "import/no-namespace": "off",
              "@typescript-eslint/no-use-before-define": "off",
          },
      },
  ],
  ignorePatterns: ["e2e/**/*.ts", "ngcc.config.js", "jest.preset.js", "proxy.conf.sdk.js", "jest.config.ts", "dist/**, node_modules/**"],
  settings: {
      "import/internal-regex": "^@(sdo|slb-planck-ui|slb-planck)/",
  },
};
