import { Component, inject, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../../../../core/services/auth.service';
import { ThemeService } from '../../../../core/services/theme.service';
import { LanguageService } from '../../../../core/services/language.service';

interface NavItem {
  label: string;
  sublabel: string;
  route: string;
  icon: string;
  exactMatch?: boolean;
}

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive],
  templateUrl: './sidebar.component.html',
  styleUrl: './sidebar.component.css',
})
export class SidebarComponent {
  protected readonly authService = inject(AuthService);
  protected readonly themeService = inject(ThemeService);
  protected readonly lang = inject(LanguageService);
  private readonly router = inject(Router);

  readonly userName = this.authService.userName;
  readonly userRole = this.authService.userRole;
  readonly isDark = this.themeService.isDark;
  readonly isArabic = this.lang.isArabic;

  readonly navItems = computed<NavItem[]>(() => [
    {
      label: this.lang.t('nav.dashboard'),
      sublabel: this.lang.t('nav.dashboardSub'),
      route: '/dashboard',
      icon: 'dashboard',
      exactMatch: true,
    },
    {
      label: this.lang.t('nav.invoices'),
      sublabel: this.lang.t('nav.invoicesSub'),
      route: '/dashboard/invoices',
      icon: 'invoices',
    },
    {
      label: this.lang.t('nav.products'),
      sublabel: this.lang.t('nav.productsSub'),
      route: '/dashboard/products',
      icon: 'products',
    },
    {
      label: this.lang.t('nav.reports'),
      sublabel: this.lang.t('nav.reportsSub'),
      route: '/dashboard/reports',
      icon: 'reports',
    },
    {
      label: this.lang.t('nav.settings'),
      sublabel: this.lang.t('nav.settingsSub'),
      route: '/dashboard/settings',
      icon: 'settings',
    },
  ]);

  getUserInitial(): string {
    const name = this.userName() || (this.isArabic() ? 'م' : 'M');
    return name.charAt(0).toUpperCase();
  }

  toggleLanguage(): void {
    this.lang.toggleLanguage();
  }

  toggleTheme(): void {
    this.themeService.toggleTheme();
  }

  onLogout(): void {
    this.authService.logout();
  }
}
