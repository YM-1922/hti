# Login loading issue

## Root cause

The form used a native `POST` to `/auth/login` while also binding `@onsubmit="OnFormSubmit"` to a Blazor event handler. Blazor intercepts event-bound form submissions by default. The handler only set `_submitting = true`; it did not call the endpoint, authenticate, navigate, or reset the flag. The submit button became disabled and displayed a spinner indefinitely.

## Fix

Removed the Blazor submit handler and the `_submitting` flag from `Components/Pages/Account/Login.razor`. The form now submits natively to `/auth/login`, allowing the existing server endpoint to validate credentials, establish the Identity cookie, and return its redirect. The button remains enabled until normal navigation begins.

## Verification status

Source-level cause and fix are confirmed by inspection, and the full solution now builds. Live login, cookie/session, redirect, invalid-password, and logout checks remain unverified because `.` + `SQLEXPRESS` could not be reached.
