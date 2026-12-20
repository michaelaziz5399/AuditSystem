import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../core/services/auth.service';
import { LanguageService } from '../../core/services/language.service';
import { ChangePasswordModalComponent } from '../../features/dashboard/components/change-password-modal/change-password-modal.component';

interface AuditActivity {
  id: string;
  action: string;
  module: string;
  actor: string;
  timestamp: string;
  status: 'SUCCESS' | 'WARNING' | 'INFO';
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, ChangePasswordModalComponent],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css',
})
export class DashboardComponent implements OnInit {
  protected readonly authService: AuthService = inject(AuthService);
  protected readonly lang: LanguageService = inject(LanguageService);

  readonly user = this.authService.user;
  readonly userName = this.authService.userName;
  readonly userRole = this.authService.userRole;
  readonly token = this.authService.token;
  readonly isArabic = this.lang.isArabic;
  readonly loginTime = signal(new Date());
  readonly showChangePasswordModal = signal(false);

  readonly recentActivities = computed<AuditActivity[]>(() => [
    {
      id: 'AUD-9402',
      action: this.isArabic()
        ? 'تم إنشاء رمز مصادقة الجلسة'
        : 'Session Authentication Token Generated',
      module: this.isArabic() ? 'الهوية والوصول' : 'Identity & Access',
      actor: this.isArabic() ? 'بوابة المصادقة' : 'Auth Gateway',
      timestamp: this.isArabic() ? 'الآن' : 'Just now',
      status: 'SUCCESS',
    },
    {
      id: 'AUD-9399',
      action: this.isArabic()
        ? 'فحص الامتثال لسياسة الأمان'
        : 'Security Policy Compliance Check',
      module: this.isArabic() ? 'الحوكمة' : 'Governance',
      actor: this.isArabic() ? 'النظام التلقائي' : 'System Automated',
      timestamp: this.isArabic() ? 'منذ 12 دقيقة' : '12 mins ago',
      status: 'SUCCESS',
    },
    {
      id: 'AUD-9388',
      action: this.isArabic()
        ? 'تصدير سجل الحركات المالية'
        : 'Financial Ledger Trail Export',
      module: this.isArabic() ? 'تقارير التدقيق' : 'Audit Reports',
      actor: this.isArabic() ? 'المراجع الرئيسي' : 'Lead Auditor',
      timestamp: this.isArabic() ? 'منذ 45 دقيقة' : '45 mins ago',
      status: 'INFO',
    },
    {
      id: 'AUD-9372',
      action: this.isArabic()
        ? 'التحقق من الصلاحيات المرتفعة'
        : 'Elevated Privilege Validation',
      module: this.isArabic() ? 'سياسة RBAC' : 'RBAC Policy',
      actor: this.isArabic() ? 'عقدة الأمان' : 'SecOps Node',
      timestamp: this.isArabic() ? 'منذ ساعتين' : '2 hours ago',
      status: 'SUCCESS',
    },
  ]);

  ngOnInit(): void {}

  openChangePasswordModal(): void {
    this.showChangePasswordModal.set(true);
  }

  onModalClosed(): void {
    this.showChangePasswordModal.set(false);
  }

  get userIdentifier(): string {
    return this.userName() || (this.isArabic() ? 'المراجع المعتمد' : 'Active Auditor');
  }

  get maskedToken(): string {
    const t = this.token();
    if (!t) return this.isArabic() ? 'لا يوجد رمز نشط' : 'No active token';
    if (t.length <= 20) return t;
    return `${t.substring(0, 10)}...${t.substring(t.length - 8)}`;
  }

  onLogout(): void {
    this.authService.logout();
  }
}
