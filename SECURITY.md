# Security

Foreman is pre-alpha. There are no supported releases yet, so fixes land on `main`.

## Reporting a vulnerability

Please report security problems privately through GitHub: on this repository, open the **Security** tab and choose **Report a vulnerability**. Don't open a public issue for a vulnerability.

Include what you found, how to reproduce it and what an attacker could do with it. You'll get a reply as soon as I can manage, and credit in the fix if you want it.

## Scope

Of particular interest: anything that lets text from an issue, a pull request, a plan or a model run script in the browser, lets a sandbox session reach a host outside its allowlist, leaks a token or key into a log or a file, or merges a pull request without the owner's click.
