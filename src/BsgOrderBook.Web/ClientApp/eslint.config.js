import babelParser from '@babel/eslint-parser'
import js from '@eslint/js'
import prettier from 'eslint-config-prettier'
import checkFile from 'eslint-plugin-check-file'
import reactHooks from 'eslint-plugin-react-hooks'
import reactRefresh from 'eslint-plugin-react-refresh'
import globals from 'globals'

const typescriptParserOptions = (plugins) => ({
    requireConfigFile: false,
    sourceType: 'module',
    babelOptions: {
        parserOpts: {
            plugins,
        },
    },
})

export default [
    { ignores: ['dist', 'node_modules', 'wwwroot'] },
    js.configs.recommended,
    {
        files: ['**/*.ts'],
        languageOptions: {
            parser: babelParser,
            parserOptions: typescriptParserOptions(['typescript']),
            globals: globals.browser,
        },
    },
    {
        files: ['**/*.tsx'],
        languageOptions: {
            parser: babelParser,
            parserOptions: typescriptParserOptions(['typescript', 'jsx']),
            globals: globals.browser,
        },
    },
    {
        files: ['**/*.{ts,tsx}'],
        rules: {
            'no-undef': 'off',
            'no-unused-vars': 'off',
        },
    },
    {
        files: ['src/**/*.{ts,tsx}'],
        ...reactHooks.configs.flat.recommended,
    },
    {
        files: ['src/**/*.{ts,tsx}'],
        ...reactRefresh.configs.vite,
    },
    {
        plugins: { 'check-file': checkFile },
        rules: {
            'check-file/filename-naming-convention': [
                'error',
                { 'src/**/*.{ts,tsx}': 'KEBAB_CASE' },
                { ignoreMiddleExtensions: true },
            ],
        },
    },
    prettier,
]
