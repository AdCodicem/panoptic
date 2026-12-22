import type {Config} from '@docusaurus/types';
import type * as Preset from '@docusaurus/preset-classic';
import {themes as prismThemes} from 'prism-react-renderer';

import repositoryLinks from './src/remark/repository-links';

// The site is the repository's docs/ folder, read where it is: the pages are
// the Markdown files GitHub also renders, so nothing is written twice. This
// folder (docs/website) only holds the site's configuration.
const repository = 'https://github.com/AdCodicem/panoptic';
// The record template is a form to copy, not a page.
const excluded = ['adr/adr-template.md'];

const config: Config = {
  title: 'Panoptic',
  tagline:
    'Supervises a portfolio of software projects: architecture, technologies, licenses, code quality and security.',

  future: {
    v4: true,
  },

  url: 'https://adcodicem.github.io',
  baseUrl: '/panoptic/',
  organizationName: 'AdCodicem',
  projectName: 'panoptic',
  trailingSlash: false,

  // The link check: a link to a page or a heading that does not exist fails
  // the build, in CI on every pull request.
  onBrokenLinks: 'throw',
  onBrokenAnchors: 'throw',
  markdown: {
    // .md files are CommonMark, as GitHub reads them, not MDX.
    format: 'detect',
    hooks: {
      onBrokenMarkdownLinks: 'throw',
      onBrokenMarkdownImages: 'throw',
    },
  },

  i18n: {
    defaultLocale: 'en',
    locales: ['en'],
  },

  presets: [
    [
      'classic',
      {
        docs: {
          path: '..',
          exclude: ['website/**', ...excluded],
          routeBasePath: '/',
          sidebarPath: './sidebars.ts',
          editUrl: `${repository}/edit/main/docs/`,
          beforeDefaultRemarkPlugins: [[repositoryLinks, {repository, excluded}]],
        },
        blog: false,
        theme: {
          customCss: './src/css/custom.css',
        },
      } satisfies Preset.Options,
    ],
  ],

  themeConfig: {
    colorMode: {
      respectPrefersColorScheme: true,
    },
    navbar: {
      title: 'Panoptic',
      items: [
        {to: '/requirements', label: 'Requirements', position: 'left'},
        {to: '/roadmap', label: 'Roadmap', position: 'left'},
        {to: '/adr', label: 'Decisions', position: 'left'},
        {href: repository, label: 'GitHub', position: 'right'},
      ],
    },
    footer: {
      links: [
        {
          title: 'Project',
          items: [
            {label: 'Source', href: repository},
            {label: 'Security policy', href: `${repository}/blob/main/SECURITY.md`},
            {label: 'Contributing', href: `${repository}/blob/main/CONTRIBUTING.md`},
          ],
        },
      ],
      copyright: 'Panoptic is licensed under the Apache License 2.0.',
    },
    prism: {
      theme: prismThemes.github,
      darkTheme: prismThemes.dracula,
      additionalLanguages: ['bash', 'csharp', 'json', 'yaml', 'docker'],
    },
  } satisfies Preset.ThemeConfig,
};

export default config;
