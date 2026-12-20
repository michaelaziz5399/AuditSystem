import { Injectable, signal, computed } from '@angular/core';

export type AppLang = 'ar' | 'en';

export interface Translations {
  [key: string]: any;
}

const AR_TRANSLATIONS: Translations = {
  system: {
    title: 'نظام التدقيق',
    proBadge: 'احترافي',
    subtitle: 'نظام التدقيق والمبيعات',
    protectedFooter: 'محمي بواسطة بوابة التدقيق والمصادقة الموحدة',
  },
  auth: {
    welcomeGreeting: 'أهلاً،',
    defaultUser: 'ميكي',
    defaultRole: 'مدير النظام',
    online: 'متصل',
    sessionActive: 'جلسة عمل نشطة وموثقة',
    welcomeBack: 'أهلاً بك مجدداً،',
    welcomeDescription:
      'تم تسجيل دخولك بنجاح في وحدة التدقيق وإدارة النظام. جميع العمليات وسجلات الحركات المالية والمخزون يتم مراقبتها وتشفيرها في السجل الثابت.',
    authStatus: 'حالة المصادقة والصلاحية',
    jwtLabel: 'رمز JWT:',
  },
  nav: {
    mainMenu: 'القائمة الرئيسية',
    dashboard: 'الرئيسية',
    dashboardSub: 'Dashboard',
    invoices: 'الفواتير',
    invoicesSub: 'Invoices / Sales',
    products: 'المنتجات',
    productsSub: 'Products / Inventory',
    reports: 'التقارير',
    reportsSub: 'Reports',
    settings: 'الإعدادات',
    settingsSub: 'Settings',
  },
  theme: {
    darkMode: 'الوضع الليلي',
    lightMode: 'الوضع النهاري',
    logout: 'تسجيل الخروج',
    logoutEn: 'Logout',
  },
  language: {
    switchBadge: 'EN',
    current: 'العربية',
    tooltip: 'تبديل إلى الإنجليزية',
  },
  dashboard: {
    overview: 'نظرة عامة',
    liveFeed: 'بث حي ومباشر',
    serverStatus: 'حالة الخادم',
    serverOnline: 'متصل (Online)',
    serverAddress: 'localhost:7206',
    totalAuditLogs: 'إجمالي سجلات التدقيق',
    totalLogsValue: '128,490',
    totalLogsSub: 'سجل مشفر غير قابل للتعديل',
    complianceRating: 'مستوى الامتثال الأمني',
    complianceValue: '99.98%',
    complianceSub: 'معايير SOC 2 / ISO 27001',
    securityPolicy: 'سياسة الأمان',
    policyValue: 'صلاحيات مشددة (RBAC)',
    policySub: 'توثيق نشط عبر JWT',
    recentActivityTitle: 'سجل العمليات والنشاطات الأخيرة',
    recentActivitySub: 'متابعة فورية للحركات وسجلات الوصول عبر النظام',
    table: {
      eventId: 'رقم الحدث',
      action: 'العملية',
      module: 'الوحدة',
      actor: 'المستخدم',
      time: 'الوقت',
      status: 'الحالة',
    },
  },
  changePassword: {
    title: 'تغيير كلمة المرور',
    subtitle: 'أدخل كلمة مرورك الحالية واختر كلمة مرور جديدة قوية',
    currentPassword: 'كلمة المرور الحالية',
    currentPasswordPlaceholder: 'أدخل كلمة مرورك الحالية',
    newPassword: 'كلمة المرور الجديدة',
    newPasswordPlaceholder: 'أدخل كلمة مرور جديدة',
    confirmNewPassword: 'تأكيد كلمة المرور الجديدة',
    confirmNewPasswordPlaceholder: 'أعد كتابة كلمة المرور الجديدة',
    submit: 'تحديث كلمة المرور',
    submitting: 'جارٍ التحديث...',
    cancel: 'إلغاء',
    successMessage: 'تم تغيير كلمة المرور بنجاح.',
    errorGeneric: 'فشل تغيير كلمة المرور. يرجى المحاولة مرة أخرى.',
    errorWrongCurrent: 'كلمة المرور الحالية غير صحيحة.',
    validationRequired: 'هذا الحقل مطلوب.',
    validationMinLength: 'يجب أن تتكون كلمة المرور من 8 أحرف على الأقل.',
    validationMismatch: 'كلمتا المرور غير متطابقتين.',
    strengthHint: 'يُنصح بأن تحتوي على أحرف كبيرة وصغيرة وأرقام ورموز.',
    clickToChange: 'انقر لتغيير كلمة المرور',
  },
};

const EN_TRANSLATIONS: Translations = {
  system: {
    title: 'Audit System',
    proBadge: 'PRO',
    subtitle: 'Audit & Sales Management',
    protectedFooter: 'Protected by Enterprise Audit Authentication Gateway',
  },
  auth: {
    welcomeGreeting: 'Welcome,',
    defaultUser: 'Micky',
    defaultRole: 'System Admin',
    online: 'Online',
    sessionActive: 'Session Active & Verified',
    welcomeBack: 'Welcome back,',
    welcomeDescription:
      'You are logged into the Audit Management Console. All system modifications, records, and access requests are actively monitored under your authenticated identity.',
    authStatus: 'Authentication & Authorization Status',
    jwtLabel: 'JWT Token:',
  },
  nav: {
    mainMenu: 'MAIN NAVIGATION',
    dashboard: 'Dashboard',
    dashboardSub: 'Overview & Metrics',
    invoices: 'Invoices',
    invoicesSub: 'Sales & Billing',
    products: 'Products',
    productsSub: 'Inventory & Stock',
    reports: 'Reports',
    reportsSub: 'Analytics & Audit',
    settings: 'Settings',
    settingsSub: 'System Preferences',
  },
  theme: {
    darkMode: 'Dark Mode',
    lightMode: 'Light Mode',
    logout: 'Logout',
    logoutEn: 'Sign Out',
  },
  language: {
    switchBadge: 'عربي',
    current: 'English',
    tooltip: 'Switch to Arabic',
  },
  dashboard: {
    overview: 'Overview',
    liveFeed: 'Live Feed',
    serverStatus: 'System Gateway',
    serverOnline: 'Online',
    serverAddress: 'Connected: localhost:7206',
    totalAuditLogs: 'Total Audit Logs',
    totalLogsValue: '128,490',
    totalLogsSub: 'Real-time immutable ledger',
    complianceRating: 'Compliance Rating',
    complianceValue: '99.98%',
    complianceSub: 'SOC 2 / ISO 27001 Grade',
    securityPolicy: 'Active Security Policy',
    policyValue: 'Strict RBAC Policy',
    policySub: 'Bearer Auth Token Active',
    recentActivityTitle: 'Recent System Audit Trail',
    recentActivitySub: 'Real-time ledger events and access records across the system',
    table: {
      eventId: 'Event ID',
      action: 'Action',
      module: 'Module',
      actor: 'Actor',
      time: 'Time',
      status: 'Status',
    },
  },
  changePassword: {
    title: 'Change Password',
    subtitle: 'Enter your current password and choose a new secure password',
    currentPassword: 'Current Password',
    currentPasswordPlaceholder: 'Enter your current password',
    newPassword: 'New Password',
    newPasswordPlaceholder: 'Enter a new password',
    confirmNewPassword: 'Confirm New Password',
    confirmNewPasswordPlaceholder: 'Re-enter your new password',
    submit: 'Update Password',
    submitting: 'Updating...',
    cancel: 'Cancel',
    successMessage: 'Your password has been changed successfully.',
    errorGeneric: 'Failed to change password. Please try again.',
    errorWrongCurrent: 'The current password you entered is incorrect.',
    validationRequired: 'This field is required.',
    validationMinLength: 'Password must be at least 8 characters.',
    validationMismatch: 'Passwords do not match.',
    strengthHint: 'Use uppercase, lowercase, numbers, and symbols for a stronger password.',
    clickToChange: 'Click to change password',
  },
};

@Injectable({
  providedIn: 'root',
})
export class LanguageService {
  private readonly LANG_KEY = 'lang';

  // Read initial language choice, default to 'ar'
  private readonly _currentLang = signal<AppLang>(this.getInitialLang());

  readonly currentLang = this._currentLang.asReadonly();
  readonly isArabic = computed(() => this._currentLang() === 'ar');
  readonly isEnglish = computed(() => this._currentLang() === 'en');
  readonly switchBadge = computed(() => (this._currentLang() === 'en' ? 'AR' : 'EN'));

  readonly dict = computed<Translations>(() =>
    this._currentLang() === 'ar' ? AR_TRANSLATIONS : EN_TRANSLATIONS
  );

  constructor() {
    // Synchronously apply the lang attribute on startup (dir is locked in index.html)
    this.applyLanguage(this._currentLang());
  }

  /**
   * Toggle language between Arabic ('ar') and English ('en')
   */
  toggleLanguage(): void {
    const nextLang: AppLang = this._currentLang() === 'ar' ? 'en' : 'ar';
    this.setLanguage(nextLang);
  }

  /**
   * Set specific language
   */
  setLanguage(lang: AppLang): void {
    this._currentLang.set(lang);
    this.applyLanguage(lang);

    try {
      if (typeof window !== 'undefined' && window.localStorage) {
        localStorage.setItem(this.LANG_KEY, lang);
      }
    } catch {
      // ignore storage error
    }
  }

  /**
   * Translate a dot-separated key, e.g. 'nav.dashboard'
   */
  t(path: string): string {
    const dictionary = this.dict();
    const parts = path.split('.');
    let current: any = dictionary;

    for (const part of parts) {
      if (current && typeof current === 'object' && part in current) {
        current = current[part];
      } else {
        return path;
      }
    }

    return typeof current === 'string' ? current : path;
  }

  private getInitialLang(): AppLang {
    try {
      if (typeof window !== 'undefined' && window.localStorage) {
        const saved = localStorage.getItem(this.LANG_KEY);
        if (saved === 'ar' || saved === 'en') {
          return saved;
        }
      }
    } catch {
      // fallback
    }
    return 'ar'; // Default to Arabic
  }

  private applyLanguage(lang: AppLang): void {
    if (typeof document !== 'undefined' && document.documentElement) {
      // Only update the lang attribute for accessibility/font-shaping.
      // Layout direction (dir) is permanently set in index.html and never mutated at runtime.
      document.documentElement.lang = lang;
    }
  }
}
