/** Calls to CampaignManager.API's AuthController (api/auth). Mirrors LoginDto / RegisterDto. */

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  userName: string;
  email: string;
  displayName: string;
  password: string;
  confirmPassword: string;
}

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

export function login(request: LoginRequest): Promise<void> {
  return post('/api/auth/login', request);
}

export function register(request: RegisterRequest): Promise<void> {
  return post('/api/auth/register', request);
}

export function logout(): Promise<void> {
  return post('/api/auth/logout');
}

async function post(url: string, body?: unknown): Promise<void> {
  let response: Response;
  try {
    response = await fetch(url, {
      method: 'POST',
      credentials: 'same-origin',
      headers: body === undefined ? undefined : { 'Content-Type': 'application/json' },
      body: body === undefined ? undefined : JSON.stringify(body),
    });
  } catch {
    throw new ApiError(0, ["Can't reach the server. Check your connection and try again."]);
  }

  if (!response.ok) {
    throw new ApiError(response.status, await readErrors(response));
  }
}

/**
 * The API answers with one of two shapes:
 *  - AuthController failures:      { errors: string[] }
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

  if (response.status >= 500) return ['Something went wrong on our side. Try again in a moment.'];
  return ['The request could not be completed. Try again.'];
}
