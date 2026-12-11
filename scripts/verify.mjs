// Local verify gate: unit tests plus the punctuation rule (no em dash, no en dash).
import { execFileSync } from 'node:child_process';
import { readdirSync, readFileSync, statSync } from 'node:fs';
import { join, extname } from 'node:path';

const TEXT_EXT = new Set(['.js', '.mjs', '.json', '.md', '.html', '.css', '.yml', '.yaml', '.txt']);
const SKIP_DIRS = new Set(['node_modules', '.git', 'Library', 'Temp', 'Logs', 'Builds', '.utmp', 'Obj']);

function walk(dir) {
  const out = [];
  for (const name of readdirSync(dir)) {
    if (SKIP_DIRS.has(name)) continue;
    const full = join(dir, name);
    if (statSync(full).isDirectory()) out.push(...walk(full));
    else if (TEXT_EXT.has(extname(full))) out.push(full);
  }
  return out;
}

console.log('Running unit tests...');
execFileSync(process.execPath, ['--test'], { stdio: 'inherit' });

console.log('Checking punctuation rule...');
let violations = 0;
for (const file of walk(process.cwd())) {
  const text = readFileSync(file, 'utf8');
  if (text.includes('\u2014') || text.includes('\u2013')) {
    console.error(`Dash violation: ${file}`);
    violations++;
  }
}
if (violations > 0) {
  console.error(`Verify FAILED with ${violations} punctuation violation(s).`);
  process.exit(1);
}
console.log('Verify passed: tests green, punctuation rule clean.');
