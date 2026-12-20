import { isSetUp, isCode, cookie, reply, isOwnPage } from "./_auth.js";

export async function POST(req) {
  if (!isSetUp) return reply(503, { error: "This site has no access code yet. Add SITE_CODE (8 or more characters) in the Vercel project settings and deploy again." });
  if (!isOwnPage(req)) return reply(403, { error: "Sign in from the app's own page." });
  const body = await req.json().catch(() => null);
  if (isCode(body?.code)) return reply(200, { ok: true }, { "Set-Cookie": cookie() });
  // shortcut: one second per guess and no lockout, add Vercel's rate limit if the site is ever attacked
  await new Promise(r => setTimeout(r, 1000));
  return reply(401, { error: "That code is not right." });
}
