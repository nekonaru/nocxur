import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';

test('web menu version tag matches package version', () => {
  const pkg = JSON.parse(readFileSync(new URL('../package.json', import.meta.url), 'utf8'));
  const html = readFileSync(new URL('../index.html', import.meta.url), 'utf8');
  const m = html.match(/<div class="versionTag">(v[^<]+)<\/div>/);
  assert.ok(m, 'versionTag element exists in index.html');
  assert.equal(m[1], `v${pkg.version}`);
});
