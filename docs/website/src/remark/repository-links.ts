import path from 'node:path';

type Node = {type: string; url?: string; children?: Node[]};
type File = {path?: string; history: string[]};
type Options = {repository: string; excluded: string[]};

// The pages are the files of docs/, which also link to files outside it
// (SECURITY.md, the source code) or to files of docs/ the site leaves out. On GitHub those links work as they are; on
// the site they would lead nowhere, so they are pointed at the repository.
// Links between pages of docs/ are left alone: the build checks them.
const docsRoot = path.resolve(__dirname, '..', '..', '..');
const repositoryRoot = path.resolve(docsRoot, '..');
const websiteRoot = path.join(docsRoot, 'website');

const isInside = (parent: string, child: string): boolean =>
  child === parent || child.startsWith(parent + path.sep);

export default function repositoryLinks({repository, excluded}: Options) {
  const notPages = excluded.map((file) => path.join(docsRoot, file));
  return (tree: Node, file: File): void => {
    const source = file.path ?? file.history[0];
    if (!source) {
      return;
    }

    const visit = (node: Node): void => {
      if ((node.type === 'link' || node.type === 'definition') && node.url) {
        node.url = rewrite(node.url, source, repository, notPages);
      }
      node.children?.forEach(visit);
    };
    visit(tree);
  };
}

function rewrite(url: string, source: string, repository: string, notPages: string[]): string {
  if (/^([a-z][a-z0-9+.-]*:|#|\/)/i.test(url)) {
    return url; // absolute, a heading of the same page, or a site path
  }

  const [target, fragment] = url.split('#', 2);
  const resolved = path.resolve(path.dirname(source), decodeURIComponent(target));
  const leavesTheSite =
    !isInside(docsRoot, resolved) ||
    isInside(websiteRoot, resolved) ||
    notPages.includes(resolved) ||
    !/\.mdx?$/.test(resolved);
  if (!leavesTheSite || !isInside(repositoryRoot, resolved)) {
    return url;
  }

  const relative = path.relative(repositoryRoot, resolved).split(path.sep).join('/');
  const kind = path.extname(resolved) === '' ? 'tree' : 'blob';
  return `${repository}/${kind}/main/${relative}${fragment ? `#${fragment}` : ''}`;
}
