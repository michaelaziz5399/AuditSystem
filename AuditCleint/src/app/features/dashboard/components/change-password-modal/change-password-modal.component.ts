import {
  Component,
  inject,
  output,
  signal,
  computed,
  OnInit,
  OnDestroy,
  ElementRef,
  HostListener,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { ReactiveFormsModule, FormBuilder, Validators, AbstractControl, ValidationErrors } from '@angular/forms';
import { AuthService } from '../../../../core/services/auth.service';
import { LanguageService } from '../../../../core/services/language.service';

/** Cross-field validator: newPassword must equal confirmNewPassword */
function passwordsMatchValidator(group: AbstractControl): ValidationErrors | null {
  const np = group.get('newPassword')?.value;
  const cp = group.get('confirmNewPassword')?.value;
  return np && cp && np !== cp ? { passwordsMismatch: true } : null;
}

@Component({
  selector: 'app-change-password-modal',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './change-password-modal.component.html',
  styleUrl: './change-password-modal.component.css',
})
export class ChangePasswordModalComponent implements OnInit, OnDestroy {
  // Emitted when the user closes the modal (success or cancel)
  readonly closed = output<void>();

  private readonly fb: FormBuilder = inject(FormBuilder);
  private readonly authService: AuthService = inject(AuthService);
  private readonly http: HttpClient = inject(HttpClient);
  readonly lang: LanguageService = inject(LanguageService);
  private readonly elRef: ElementRef = inject(ElementRef);

  readonly isArabic = this.lang.isArabic;

  // UI state signals
  readonly isSubmitting = signal(false);
  readonly successMessage = signal<string | null>(null);
  readonly errorMessage = signal<string | null>(null);

  // Password visibility toggles
  readonly showCurrentPassword = signal(false);
  readonly showNewPassword = signal(false);
  readonly showConfirmPassword = signal(false);

  readonly form = this.fb.group(
    {
      currentPassword: ['', [Validators.required]],
      newPassword: ['', [Validators.required, Validators.minLength(8)]],
      confirmNewPassword: ['', [Validators.required]],
    },
    { validators: passwordsMatchValidator }
  );

  // Convenience getters
  get currentPasswordCtrl() { return this.form.get('currentPassword'); }
  get newPasswordCtrl()     { return this.form.get('newPassword'); }
  get confirmPasswordCtrl() { return this.form.get('confirmNewPassword'); }

  /** True when the form's cross-field mismatch error is active AND confirm was touched */
  readonly passwordsMismatch = computed(() => {
    const ctrl = this.confirmPasswordCtrl;
    return (
      this.form.hasError('passwordsMismatch') &&
      (ctrl?.touched || ctrl?.dirty)
    );
  });

  ngOnInit(): void {
    // Trap focus inside modal and prevent body scroll
    document.body.style.overflow = 'hidden';
  }

  ngOnDestroy(): void {
    document.body.style.overflow = '';
  }

  @HostListener('document:keydown.escape')
  onEscape(): void {
    if (!this.isSubmitting()) {
      this.close();
    }
  }

  close(): void {
    this.closed.emit();
  }

  onBackdropClick(event: MouseEvent): void {
    const target = event.target as HTMLElement;
    if (target.id === 'modal-backdrop') {
      this.close();
    }
  }

  toggleVisibility(field: 'current' | 'new' | 'confirm'): void {
    if (field === 'current') this.showCurrentPassword.update(v => !v);
    else if (field === 'new') this.showNewPassword.update(v => !v);
    else this.showConfirmPassword.update(v => !v);
  }

  onSubmit(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.isSubmitting()) return;

    this.isSubmitting.set(true);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    const { currentPassword, newPassword, confirmNewPassword } = this.form.getRawValue();
    const payload = {
      currentPassword: currentPassword!,
      newPassword: newPassword!,
      confirmNewPassword: confirmNewPassword!,
    };

    const token = this.authService.getToken();
    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`,
      'Content-Type': 'application/json',
    });

    this.http
      .post('https://localhost:7206/api/Auth/change-password', payload, { headers })
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.successMessage.set(this.lang.t('changePassword.successMessage'));
          this.form.reset();
          
          // تأخير الإغلاق بشكل آمن
          setTimeout(() => {
            try {
              this.close();
            } catch (e) {
              // تجاهل الخطأ لو الكومبوننت اتدمر بالفعل
            }
          }, 2200);
        },
        error: (err: any) => {
          this.isSubmitting.set(false);
          const status = err?.status;
          if (status === 400 || status === 401) {
            this.errorMessage.set(this.lang.t('changePassword.errorWrongCurrent'));
          } else {
            const msg = err?.error?.message || err?.error?.title || null;
            this.errorMessage.set(msg ?? this.lang.t('changePassword.errorGeneric'));
          }
        },
      });
  }
}
