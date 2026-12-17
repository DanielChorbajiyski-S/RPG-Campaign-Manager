/** Shared fetch wrapper for CampaignManager.API. Every call goes through the /api proxy with the auth cookie. */

/** Thrown when the API refuses a request. `messages` are safe to show to the user. */
export class ApiError extends Error {
  readonly status: number;
  readonly messages: string[];

  constructor(status: number, messages: string[]) {
    super(messages.join(' '));
    this.status = status;
    this.messages = messages;
  }
}

/** Called on any 401 (session expired or signed out elsewhere). The session provider registers it. */
let onUnauthorized: (() => void) | null = null;

export function setUnauthorizedHandler(handler: (() => void) | null): void {
  onUnauthorized = handler;
}

type QueryValue = string | number | boolean | null | undefined;

export interface RequestOptions {
  method?: 'GET' | 'POST' | 'PUT' | 'DELETE';
  body?: unknown;
  query?: Record<string, QueryValue>;
  signal?: AbortSignal;
}

export async function request<T = void>(url: string, options: RequestOptions = {}): Promise<T> {
  const { method = 'GET', body, query, signal } = options;

  // FormData (file uploads) is sent as-is: the browser writes the multipart Content-Type and boundary.
  const isForm = body instanceof FormData;

  let response: Response;
  try {
    response = await fetch(withQuery(url, query), {
      method,
      signal,
      credentials: 'same-origin',
      headers: body === undefined || isForm ? undefined : { 'Content-Type': 'application/json' },
      body: body === undefined ? undefined : isForm ? body : JSON.stringify(body),
    });
  } catch (error) {
    if (signal?.aborted) throw error; // the caller cancelled; not a network problem
    throw new ApiError(0, ["Can't reach the server. Check your connection and try again."]);
  }

  if (!response.ok) {
    if (response.status === 401) onUnauthorized?.();
    throw new ApiError(response.status, await readErrors(response));
  }

  if (response.status === 204 || response.headers.get('Content-Length') === '0') {
    return undefined as T;
  }

  return (await response.json()) as T;
}

function withQuery(url: string, query?: Record<string, QueryValue>): string {
  if (!query) return url;

  const params = new URLSearchParams();
  for (const [key, value] of Object.entries(query)) {
    if (value !== undefined && value !== null && value !== '') params.set(key, String(value));
  }

  const text = params.toString();
  return text ? `${url}?${text}` : url;
}

/**
 * The API answers with one of two shapes:
 *  - service and auth failures:    { errors: string[] }
 *  - [ApiController] model errors: { title, errors: { Field: string[] } }  (ProblemDetails)
 */
async function readErrors(response: Response): Promise<string[]> {
  try {
    const body: unknown = await response.json();
    if (body && typeof body === 'object' && 'errors' in body) {
      const errors = (body as { errors: unknown }).errors;
      if (Array.isArray(errors)) return errors.map(String);
      if (errors && typeof errors === 'object') return Object.values(errors).flat().map(String);
    }
  } catch {
    // Not JSON: fall through to a generic message.
  }

  if (response.status === 401) return ['Your session has ended. Log in again.'];
  if (response.status === 403) return ["You don't have access to this."];
  if (response.status >= 500) return ['Something went wrong on our side. Try again in a moment.'];
  return ['The request could not be completed. Try again.'];
}

/** Turns anything thrown by a request into a message list for the UI. */
export function errorMessages(error: unknown): string[] {
  return error instanceof ApiError ? error.messages : ['Something went wrong. Try again.'];
}
