import { computed, Injectable, signal } from '@angular/core';

import { AuthResponse } from './models/auth-response.model';
import { User } from './models/user.model';

const TOKEN_STORAGE_KEY = 'auth_token';
const USER_STORAGE_KEY = 'auth_user';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly _token = signal<string | null>(this.readToken());
  private readonly _user = signal<User | null>(this.readUser());

  readonly token = this._token.asReadonly();
  readonly user = this._user.asReadonly();
  readonly isAuthenticated = computed(() => this._token() !== null);

  setSession(response: AuthResponse): void {
    const user = this.mapUser(response);

    this._token.set(response.token);
    this._user.set(user);

    const storage = this.getStorage();
    storage?.setItem(TOKEN_STORAGE_KEY, response.token);
    storage?.setItem(USER_STORAGE_KEY, JSON.stringify(user));
  }

  logout(): void {
    this._token.set(null);
    this._user.set(null);

    const storage = this.getStorage();
    storage?.removeItem(TOKEN_STORAGE_KEY);
    storage?.removeItem(USER_STORAGE_KEY);
  }

  private readToken(): string | null {
    return this.getStorage()?.getItem(TOKEN_STORAGE_KEY) ?? null;
  }

  private readUser(): User | null {
    const value = this.getStorage()?.getItem(USER_STORAGE_KEY);
    if (!value) {
      return null;
    }

    try {
      return JSON.parse(value) as User;
    } catch {
      this.getStorage()?.removeItem(USER_STORAGE_KEY);
      return null;
    }
  }

  private getStorage(): Storage | null {
    if (typeof window === 'undefined') {
      return null;
    }

    return window.localStorage;
  }

  private mapUser(response: AuthResponse): User {
    return {
      id: response.userId,
      email: response.email,
      fullName: response.fullName,
    };
  }
}
