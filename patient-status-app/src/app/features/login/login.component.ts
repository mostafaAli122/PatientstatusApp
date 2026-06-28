import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AuthService, LoginRequest } from '../../core/auth/auth.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule],
  template: `
    <div class="auth">
      <div class="auth_left">
        <div class="card">
          <div class="text-center mb-2">
            <div class="logo-box">
              <svg viewBox="0 0 60 60" width="60" height="60" xmlns="http://www.w3.org/2000/svg">
                <rect width="60" height="60" rx="6" fill="#ed1b2b"/>
                <line x1="15" y1="15" x2="45" y2="45" stroke="white" stroke-width="5" stroke-linecap="round"/>
                <line x1="45" y1="15" x2="15" y2="45" stroke="white" stroke-width="5" stroke-linecap="round"/>
              </svg>
            </div>
          </div>
          <div class="card-body">
            <div class="card-title">WELCOME TO LIVE-CARE</div>
            <small class="subtitle">Please enter your credentials to login.</small>
            <form (ngSubmit)="login()">
              <div class="form-group">
                <select [(ngModel)]="selectedProject" name="project" class="form-control">
                  @for (p of projects; track p.id) {
                    <option [value]="p.id">{{ p.name }}</option>
                  }
                </select>
              </div>
              <div class="form-group">
                <input type="text" [(ngModel)]="userId" name="userId" placeholder="Enter Doctor ID" class="form-control" required />
              </div>
              <div class="form-group">
                <input type="password" [(ngModel)]="password" name="password" placeholder="Enter Password" class="form-control" autocomplete="off" required />
              </div>
              @if (error()) {
                <div class="alert-error">{{ error() }}</div>
              }
              <div class="form-footer">
                <button type="submit" [disabled]="isLoading()" class="btn-submit">
                  {{ isLoading() ? 'Logging in...' : 'Submit' }}
                </button>
              </div>
              <div class="admin-link">
                <a (click)="goToAdminLogin()" href="javascript:void(0)">Admin Login</a>
              </div>
            </form>
          </div>
        </div>
      </div>
      <div class="auth_right">
        <div class="carousel-content">
          <div class="phone-mockup">
            <div class="phone-screen">
              <div class="phone-header">12:22</div>
              <div class="phone-body">
                <div class="payment-title">اختر طريقة الدفع</div>
                <div class="payment-options">
                  <div class="payment-option">Visa</div>
                  <div class="payment-option">Mada مدى</div>
                  <div class="payment-option">MasterCard</div>
                  <div class="payment-option">Installments</div>
                </div>
              </div>
            </div>
          </div>
          <h4>Login Authentication</h4>
          <p>Please enter the mobile number and the medical file number</p>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .auth { display: flex; min-height: 100vh; }
    .auth_left { width: 380px; min-width: 340px; display: flex; align-items: center; justify-content: center; padding: 2rem; background: #fff; box-shadow: 2px 0 16px rgba(0,0,0,0.08); z-index: 1; }
    .card { width: 100%; }
    .text-center { text-align: center; }
    .mb-2 { margin-bottom: 1.5rem; }
    .logo-box { display: inline-block; }
    .card-title { font-size: 1.1rem; font-weight: 700; color: #222; margin-bottom: 0.25rem; letter-spacing: 0.5px; }
    .subtitle { color: #666; font-size: 0.9rem; display: block; margin-bottom: 1.5rem; }
    .subtitle span { color: #ed1b2b; }
    .card-body { padding: 0; }
    .form-group { margin-bottom: 1rem; }
    .form-control { width: 100%; padding: 0.65rem 1rem; border: 1px solid #dde; border-radius: 4px; font-size: 0.95rem; box-sizing: border-box; outline: none; color: #444; background: #fafafa; }
    .form-control:focus { border-color: #ed1b2b; background: #fff; }
    select.form-control { appearance: auto; cursor: pointer; }
    .alert-error { background: #fde8e8; color: #c00; border: 1px solid #f5c6c6; border-radius: 4px; padding: 0.6rem 1rem; margin-bottom: 0.75rem; font-size: 0.9rem; }
    .form-footer { margin-top: 1rem; }
    .btn-submit { width: 100%; padding: 0.75rem; background: #ed1b2b; color: white; border: none; border-radius: 4px; font-size: 1rem; cursor: pointer; font-weight: 600; letter-spacing: 0.5px; transition: background 0.2s; }
    .btn-submit:hover:not(:disabled) { background: #c0001e; }
    .btn-submit:disabled { background: #f89099; cursor: not-allowed; }
    .admin-link { text-align: center; margin-top: 1rem; font-size: 0.85rem; }
    .admin-link a { color: #ed1b2b; text-decoration: none; }
    .admin-link a:hover { text-decoration: underline; }
    .auth_right { flex: 1; background: #f0f0f0; display: flex; align-items: center; justify-content: center; flex-direction: column; padding: 3rem 2rem; text-align: center; }
    .carousel-content { display: flex; flex-direction: column; align-items: center; gap: 2rem; }
    .phone-mockup { background: #222; border-radius: 24px; padding: 10px; width: 220px; box-shadow: 0 8px 32px rgba(0,0,0,0.25); }
    .phone-screen { background: #fff; border-radius: 16px; padding: 1rem; min-height: 280px; }
    .phone-header { font-size: 0.75rem; color: #888; text-align: right; margin-bottom: 0.5rem; }
    .phone-body { padding: 0.5rem; }
    .payment-title { font-size: 0.95rem; font-weight: 600; text-align: center; margin-bottom: 1rem; color: #333; }
    .payment-options { display: grid; grid-template-columns: 1fr 1fr; gap: 0.5rem; }
    .payment-option { border: 1px solid #ddd; border-radius: 8px; padding: 0.75rem; font-size: 0.8rem; text-align: center; background: #fafafa; font-weight: 500; }
    .carousel-content h4 { font-size: 1.5rem; font-weight: 700; color: #222; margin: 0; }
    .carousel-content p { color: #666; font-size: 0.95rem; margin: 0; }
  `]
})
export class LoginComponent {
  userId = '';
  password = '';
  selectedProject = 1;
  isLoading = signal(false);
  error = signal<string | null>(null);

  projects = [
    { id: 1, name: 'Test KSA' },
    { id: 2, name: 'HMG' },
    { id: 3, name: 'KFSH' },
  ];

  constructor(private auth: AuthService, private router: Router) {}

  async login() {
    this.isLoading.set(true);
    this.error.set(null);
    try {
      const req: LoginRequest = {
        userId: this.userId,
        password: this.password,
        projectId: this.selectedProject,
      };
      const result = await this.auth.login(req);
      if (result.isAuthenticated) {
        this.router.navigate(['/dashboard/queue']);
      } else {
        this.error.set('Invalid credentials.');
      }
    } catch (e) {
      this.error.set('Login failed.');
    } finally {
      this.isLoading.set(false);
    }
  }

  goToAdminLogin(): void {
    this.router.navigate(['/admin-login']);
  }
}
