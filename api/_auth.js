// The hosted copy opens with one shared code, kept in the project's SITE_CODE setting on Vercel.
import { createHmac, timingSafeEqual } from "node:crypto";

const code = process.env.SITE_CODE ?? "";
export const isSetUp = code.length >= 8;
const key = text => createHmac("sha256", "dewalt-finder " + code).update(text).digest();   // changing the code signs everyone out
const same = (a, b) => a.length === b.length && timingSafeEqual(a, b);

export const isCode = text => isSetUp && same(key(String(text)), key(code));
export const cookie = () => `df=${key("signed in").toString("hex")}; Path=/; HttpOnly; Secure; SameSite=Strict; Max-Age=${90 * 86400}`;
export const isSignedIn = req => isSetUp && same(Buffer.from((req.headers.get("cookie") ?? "").match(/(?:^|;\s*)df=([0-9a-f]{64})(?:;|$)/)?.[1] ?? "", "hex"), key("signed in"));
export const reply = (status, body, headers = {}) => Response.json(body, { status, headers: { "Cache-Control": "no-store", ...headers } });
/** A change must come from our own page. */
export const isOwnPage = req => req.headers.get("content-type") === "application/json" && req.headers.get("origin") === new URL(req.url).origin;
