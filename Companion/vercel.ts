// SPDX-License-Identifier: MIT
const origin = process.env.COMPANION_ORIGIN;
if (!origin || !/^https:\/\/[a-z0-9-]+\.onrender\.com$/i.test(origin)) {
  throw new Error("Set COMPANION_ORIGIN to the HTTPS Render origin without a trailing slash.");
}

export const config = {
  framework: null,
  outputDirectory: "wwwroot",
  rewrites: [{ source: "/api/:path*", destination: origin + "/api/:path*" }]
};
