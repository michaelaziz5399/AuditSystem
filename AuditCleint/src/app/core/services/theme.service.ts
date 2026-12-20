import { Injectable, signal, computed } from '@angular/core';

export type AppTheme = 'dark' | 'light';

@Injectable({
  providedIn: 'root',
})
export class ThemeService {
  private readonly THEME_KEY = 'theme';

  private readonly _isDark = signal<boolean>(this.initTheme());

  readonly isDark = this._isDark.asReadonly();
  readonly theme = computed<AppTheme>(() => (this._isDark() ? 'dark' : 'light'));

  /**
   * Directly and synchronously toggle the 'dark' class on <html>
   */
  toggleTheme(): void {
    if (typeof document !== 'undefined' && document.documentElement) {
      const isDark = document.documentElement.classList.toggle('dark');
      this._isDark.set(isDark);
      try {
        localStorage.setItem(this.THEME_KEY, isDark ? 'dark' : 'light');
      } catch {
        // ignore storage access error
      }
    }
  }

  /**
   * Explicitly set theme
   */
  setTheme(theme: AppTheme): void {
    const isDark = theme === 'dark';
    if (typeof document !== 'undefined' && document.documentElement) {
      document.documentElement.classList.toggle('dark', isDark);
      this._isDark.set(isDark);
      try {
        localStorage.setItem(this.THEME_KEY, theme);
      } catch {
        // ignore storage access error
      }
    }
  }

  private initTheme(): boolean {
    if (typeof window === 'undefined') return true;

    try {
      const savedTheme = localStorage.getItem(this.THEME_KEY);
      const isDark = savedTheme !== 'light'; // Default to dark

      if (typeof document !== 'undefined' && document.documentElement) {
        document.documentElement.classList.toggle('dark', isDark);
      }

      return isDark;
    } catch {
      if (typeof document !== 'undefined' && document.documentElement) {
        document.documentElement.classList.add('dark');
      }
      return true;
    }
  }
}
