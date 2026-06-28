import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { AuthService } from '../../core/auth/auth.service';
import { ToastService } from '../../services/toast.service';
import { NotificationsApiService } from './notifications-api.service';
import {
  AdminNotificationItem,
  CreateNotificationRequest,
  DoctorNotificationItem,
  NotificationDoctor,
  NotificationReadReceipt,
} from '../../shared/models/notification.models';

@Component({
  selector: 'app-notifications',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="notifications-shell">
      <div class="notifications-header">
        <h2>Notification Center</h2>
        <div class="header-actions">
          <button class="btn btn-secondary" (click)="reload()" [disabled]="isLoading() || isSubmitting()">
            {{ isLoading() ? 'Refreshing...' : 'Refresh' }}
          </button>
          @if (!isAdminMode()) {
            <button class="btn btn-primary" (click)="markAllAsRead()" [disabled]="isLoading() || unreadCount() === 0">
              Mark All Read ({{ unreadCount() }})
            </button>
          }
        </div>
      </div>

      @if (errorMessage()) {
        <div class="error-box">{{ errorMessage() }}</div>
      }

      @if (isAdminMode()) {
        <section class="panel">
          <h3>Send Notification</h3>
          <form (ngSubmit)="submitNotification()" class="compose-form">
            <label>
              Subject
              <input type="text" [(ngModel)]="title" name="title" required maxlength="200" />
            </label>
            <label>
              Message
              <textarea [(ngModel)]="noticeMessage" name="noticeMessage" rows="4" required></textarea>
            </label>
            <label>
              Send To
              <select [(ngModel)]="sendType" name="sendType">
                <option [ngValue]="1">All Doctors</option>
                <option [ngValue]="2">Specific Doctors</option>
              </select>
            </label>

            @if (sendType === 2) {
              <label>
                Selection Mode
                <select [(ngModel)]="specificTargetMode" name="specificTargetMode">
                  <option [ngValue]="'doctors'">Individual Doctors</option>
                  <option [ngValue]="'specialties'">Clinic / Specialty</option>
                </select>
              </label>

              @if (specificTargetMode === 'specialties') {
                <label>
                  Clinic / Specialty
                  <select multiple [ngModel]="selectedSpecialties()" (ngModelChange)="onSpecialtySelectionChange($event)" name="specialties">
                    @for (specialty of availableSpecialties(); track specialty) {
                      <option [ngValue]="specialty">{{ specialty }}</option>
                    }
                  </select>
                </label>
              }

              <label>
                Doctors
                <select multiple [ngModel]="selectedDoctorIds()" (ngModelChange)="onDoctorSelectionChange($event)" name="doctorIds" [disabled]="specificTargetMode === 'specialties'">
                  @for (doctor of filteredDoctors(); track doctor.doctorUserId) {
                    <option [ngValue]="doctor.doctorUserId">{{ doctor.doctorName }} ({{ doctor.doctorUserId }}) - {{ doctor.specialty }}</option>
                  }
                </select>
              </label>
            }

            <label>
              Attachments
              <input type="file" multiple (change)="onFileSelection($event)" />
            </label>
            @if (selectedFiles().length > 0) {
              <ul class="files-list">
                @for (file of selectedFiles(); track file.name + '-' + file.size) {
                  <li>{{ file.name }} ({{ formatBytes(file.size) }})</li>
                }
              </ul>
            }

            <div class="form-actions">
              <button class="btn btn-primary" type="submit" [disabled]="isSubmitting()">
                {{ isSubmitting() ? 'Sending...' : 'Send Notification' }}
              </button>
            </div>
          </form>
        </section>

        <section class="panel">
          <h3>Sent Notifications</h3>
          @if (adminNotifications().length === 0) {
            <div class="empty-state">No sent notifications yet.</div>
          } @else {
            <div class="list-grid">
              @for (item of adminNotifications(); track item.notificationId) {
                <article class="notification-card">
                  <div class="card-header">
                    <h4>{{ item.title }}</h4>
                    <span class="pill">{{ item.sendType === 1 ? 'All Doctors' : 'Specific' }}</span>
                  </div>
                  <p>{{ item.noticeMessage }}</p>
                  <div class="meta">By {{ item.createdByName }} · {{ item.createdAt | date: 'medium' }}</div>
                  <div class="meta">Read {{ item.readCount }}/{{ item.totalRecipients }}</div>
                  <button class="link-button" (click)="loadReadReceipts(item.notificationId)">
                    View Seen/Read Doctors
                  </button>

                  @if (selectedReceiptNotificationId() === item.notificationId) {
                    <div class="receipt-wrap">
                      @if (isReceiptLoading()) {
                        <div class="meta">Loading read receipts...</div>
                      } @else if (readReceipts().length === 0) {
                        <div class="meta">No recipients found.</div>
                      } @else {
                        <div class="receipt-grid">
                          <div>
                            <div class="receipt-title">Seen / Read</div>
                            <ul>
                              @for (r of seenDoctors(); track r.doctorUserId) {
                                <li>{{ r.doctorName }} @if (r.readAt) {<span>({{ r.readAt | date: 'short' }})</span>}</li>
                              }
                            </ul>
                          </div>
                          <div>
                            <div class="receipt-title">Not Seen</div>
                            <ul>
                              @for (r of unseenDoctors(); track r.doctorUserId) {
                                <li>{{ r.doctorName }}</li>
                              }
                            </ul>
                          </div>
                        </div>
                      }
                    </div>
                  }

                  @if (item.attachmentCount > 0) {
                    <button class="link-button" (click)="downloadAttachments(item.notificationId, true, item.attachmentCount, item.attachmentFileNames)">
                      Download attachments ({{ item.attachmentCount }})
                    </button>
                  }
                </article>
              }
            </div>
          }
        </section>
      } @else {
        <section class="panel">
          <h3>Inbox</h3>
          @if (doctorNotifications().length === 0) {
            <div class="empty-state">No notifications found.</div>
          } @else {
            <div class="list-grid">
              @for (item of doctorNotifications(); track item.recipientId) {
                <article class="notification-card" [class.unread]="!item.isRead">
                  <div class="card-header">
                    <h4>{{ item.title }}</h4>
                    @if (!item.isRead) {
                      <span class="pill unread-pill">Unread</span>
                    }
                  </div>
                  <p>{{ item.noticeMessage }}</p>
                  <div class="meta">By {{ item.createdByName }} · {{ item.createdAt | date: 'medium' }}</div>
                  @if (item.readAt) {
                    <div class="meta">Read on {{ item.readAt | date: 'medium' }}</div>
                  }
                  <div class="card-actions">
                    @if (!item.isRead) {
                      <button class="btn btn-secondary" (click)="markAsRead(item)">Mark Read</button>
                    }
                    @if (item.attachmentCount > 0) {
                      <button class="btn btn-primary" (click)="downloadAttachments(item.notificationId, false, item.attachmentCount, item.attachmentFileNames)">
                        Download attachments ({{ item.attachmentCount }})
                      </button>
                    }
                  </div>
                </article>
              }
            </div>
          }
        </section>
      }
    </div>
  `,
  styles: [`
    .notifications-shell { max-width: 1100px; margin: 0 auto; padding: 1.5rem; }
    .notifications-header { display: flex; align-items: center; justify-content: space-between; margin-bottom: 1rem; gap: 1rem; }
    .header-actions { display: flex; gap: 0.75rem; }
    h2, h3, h4 { margin: 0; }
    .panel { background: #fff; border: 1px solid #d9e2ec; border-radius: 12px; padding: 1rem; margin-bottom: 1rem; box-shadow: 0 4px 12px rgba(15, 23, 42, 0.06); }
    .compose-form { display: grid; grid-template-columns: 1fr; gap: 0.75rem; }
    label { display: grid; gap: 0.35rem; color: #2b3a4b; font-weight: 600; font-size: 0.92rem; }
    input, textarea, select { border: 1px solid #b8c5d3; border-radius: 8px; padding: 0.6rem 0.7rem; font-size: 0.95rem; background: #fff; }
    select[multiple] { min-height: 140px; }
    .form-actions { display: flex; justify-content: flex-end; }
    .btn { border: none; border-radius: 8px; padding: 0.55rem 0.9rem; cursor: pointer; font-weight: 600; }
    .btn-primary { background: #0b7285; color: #fff; }
    .btn-secondary { background: #e9ecef; color: #1f2933; }
    .btn:disabled { opacity: 0.6; cursor: not-allowed; }
    .list-grid { display: grid; grid-template-columns: 1fr; gap: 0.75rem; }
    .notification-card { border: 1px solid #d9e2ec; border-radius: 10px; padding: 0.85rem; background: #fff; }
    .notification-card.unread { border-left: 4px solid #0b7285; background: #f5fbfc; }
    .card-header { display: flex; justify-content: space-between; gap: 0.75rem; align-items: center; margin-bottom: 0.5rem; }
    .card-actions { display: flex; gap: 0.5rem; margin-top: 0.75rem; flex-wrap: wrap; }
    .pill { padding: 0.2rem 0.55rem; border-radius: 999px; font-size: 0.78rem; background: #dbeafe; color: #1d4ed8; white-space: nowrap; }
    .unread-pill { background: #fee2e2; color: #b91c1c; }
    .meta { color: #52606d; font-size: 0.85rem; margin-top: 0.25rem; }
    .link-button { border: none; padding: 0; margin-top: 0.55rem; background: transparent; color: #0b7285; cursor: pointer; font-weight: 600; }
    .receipt-wrap { margin-top: 0.6rem; padding: 0.6rem; border: 1px solid #dde8f5; border-radius: 8px; background: #f8fbff; }
    .receipt-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 0.75rem; }
    .receipt-title { font-weight: 700; color: #1f2933; margin-bottom: 0.35rem; }
    .receipt-grid ul { margin: 0; padding-left: 1rem; }
    .empty-state { padding: 1rem; color: #52606d; text-align: center; }
    .error-box { background: #fff3f3; color: #b42318; border: 1px solid #fecaca; border-radius: 10px; padding: 0.75rem; margin-bottom: 1rem; }
    .files-list { margin: 0.25rem 0 0; padding-left: 1rem; color: #334e68; }

    @media (max-width: 768px) {
      .notifications-header { flex-direction: column; align-items: flex-start; }
      .header-actions { width: 100%; }
      .header-actions .btn { flex: 1; }
    }
  `]
})
export class NotificationsComponent implements OnInit {
  private readonly api = inject(NotificationsApiService);
  private readonly auth = inject(AuthService);
  private readonly toast = inject(ToastService);

  readonly isLoading = signal(false);
  readonly isSubmitting = signal(false);
  readonly errorMessage = signal<string | null>(null);

  readonly doctorNotifications = signal<DoctorNotificationItem[]>([]);
  readonly adminNotifications = signal<AdminNotificationItem[]>([]);
  readonly doctors = signal<NotificationDoctor[]>([]);
  readonly selectedDoctorIds = signal<number[]>([]);
  readonly selectedSpecialties = signal<string[]>([]);
  readonly selectedFiles = signal<File[]>([]);
  readonly unreadCount = signal(0);
  readonly readReceipts = signal<NotificationReadReceipt[]>([]);
  readonly selectedReceiptNotificationId = signal<number | null>(null);
  readonly isReceiptLoading = signal(false);

  title = '';
  noticeMessage = '';
  sendType: 1 | 2 = 1;
  specificTargetMode: 'doctors' | 'specialties' = 'doctors';

  readonly isAdminMode = computed(() => this.auth.currentAdmin() !== null);
  readonly availableSpecialties = computed(() =>
    Array.from(new Set(this.doctors().map(x => x.specialty).filter(x => !!x))).sort((a, b) => a.localeCompare(b)));

  readonly filteredDoctors = computed(() => {
    if (this.specificTargetMode !== 'specialties' || this.selectedSpecialties().length === 0) {
      return this.doctors();
    }

    const specialties = new Set(this.selectedSpecialties());
    return this.doctors().filter(x => specialties.has(x.specialty));
  });

  readonly seenDoctors = computed(() => this.readReceipts().filter(x => x.isRead));
  readonly unseenDoctors = computed(() => this.readReceipts().filter(x => !x.isRead));

  ngOnInit(): void {
    this.reload();
  }

  async reload(): Promise<void> {
    this.errorMessage.set(null);
    this.isLoading.set(true);
    try {
      if (this.isAdminMode()) {
        await this.loadAdminData();
      } else {
        await this.loadDoctorData();
      }
    } catch {
      this.errorMessage.set('Failed to load notifications.');
      this.toast.error('Failed to load notifications.');
    } finally {
      this.isLoading.set(false);
    }
  }

  async markAsRead(item: DoctorNotificationItem): Promise<void> {
    if (item.isRead) {
      return;
    }

    const doctorUserId = this.getDoctorUserId();
    if (!doctorUserId) {
      this.toast.error('Doctor session is missing. Please login again.');
      return;
    }

    try {
      await firstValueFrom(this.api.markAsRead(item.recipientId, doctorUserId));
      this.doctorNotifications.update(rows => rows.map(row =>
        row.recipientId === item.recipientId
          ? { ...row, isRead: true, readAt: new Date().toISOString() }
          : row));
      this.unreadCount.update(x => Math.max(0, x - 1));
    } catch {
      this.toast.error('Could not mark notification as read.');
    }
  }

  async markAllAsRead(): Promise<void> {
    const doctorUserId = this.getDoctorUserId();
    if (!doctorUserId) {
      this.toast.error('Doctor session is missing. Please login again.');
      return;
    }

    try {
      await firstValueFrom(this.api.markAllAsRead(doctorUserId));
      this.doctorNotifications.update(rows => rows.map(row => ({ ...row, isRead: true, readAt: row.readAt ?? new Date().toISOString() })));
      this.unreadCount.set(0);
      this.toast.success('All notifications marked as read.');
    } catch {
      this.toast.error('Could not mark all notifications as read.');
    }
  }

  onDoctorSelectionChange(value: number[] | number): void {
    const ids = Array.isArray(value) ? value.map(x => Number(x)).filter(x => x > 0) : [Number(value)].filter(x => x > 0);
    this.selectedDoctorIds.set(ids);
  }

  onSpecialtySelectionChange(value: string[] | string): void {
    const values = Array.isArray(value) ? value : [value];
    const cleaned = values.map(x => `${x}`.trim()).filter(x => x.length > 0);
    this.selectedSpecialties.set(cleaned);

    const specialties = new Set(cleaned);
    const doctorIds = this.doctors()
      .filter(x => specialties.has(x.specialty))
      .map(x => x.doctorUserId);

    this.selectedDoctorIds.set(Array.from(new Set(doctorIds)));
  }

  onFileSelection(event: Event): void {
    const input = event.target as HTMLInputElement;
    const files = input.files ? Array.from(input.files) : [];
    this.selectedFiles.set(files);
  }

  async submitNotification(): Promise<void> {
    const admin = this.auth.currentAdmin();
    if (!admin) {
      this.toast.error('Admin session is missing.');
      return;
    }

    if (!this.title.trim() || !this.noticeMessage.trim()) {
      this.toast.error('Subject and message are required.');
      return;
    }

    if (this.sendType === 2 && this.selectedDoctorIds().length === 0) {
      this.toast.error('Select at least one doctor.');
      return;
    }

    const request: CreateNotificationRequest = {
      title: this.title,
      noticeMessage: this.noticeMessage,
      sendType: this.sendType,
      createdByUserId: Number(admin.userId),
      createdByName: admin.name,
      doctorUserIds: this.sendType === 2 ? this.selectedDoctorIds() : undefined,
      attachments: this.selectedFiles(),
    };

    this.isSubmitting.set(true);
    try {
      await firstValueFrom(this.api.createNotification(request));
      this.toast.success('Notification sent successfully.');
      this.title = '';
      this.noticeMessage = '';
      this.sendType = 1;
      this.specificTargetMode = 'doctors';
      this.selectedDoctorIds.set([]);
      this.selectedSpecialties.set([]);
      this.selectedFiles.set([]);
      await this.loadAdminNotifications();
    } catch {
      this.toast.error('Failed to send notification.');
    } finally {
      this.isSubmitting.set(false);
    }
  }

  async downloadAttachments(notificationId: number, isAdmin: boolean, attachmentCount: number, attachmentNames: string[]): Promise<void> {
    const doctorUserId = !isAdmin ? this.getDoctorUserId() : null;
    if (!isAdmin && !doctorUserId) {
      this.toast.error('Doctor session is missing. Please login again.');
      return;
    }

    try {
      const blob = await firstValueFrom(this.api.downloadAttachments(notificationId, isAdmin, doctorUserId ?? undefined));
      const fileName = attachmentCount === 1 && attachmentNames.length > 0
        ? attachmentNames[0]
        : `Notification_${notificationId}_Attachments.zip`;

      const url = URL.createObjectURL(blob);
      const anchor = document.createElement('a');
      anchor.href = url;
      anchor.download = fileName;
      document.body.appendChild(anchor);
      anchor.click();
      anchor.remove();
      URL.revokeObjectURL(url);
    } catch {
      this.toast.error('Failed to download attachment(s).');
    }
  }

  formatBytes(size: number): string {
    if (size < 1024) {
      return `${size} B`;
    }
    if (size < 1024 * 1024) {
      return `${(size / 1024).toFixed(1)} KB`;
    }
    return `${(size / (1024 * 1024)).toFixed(2)} MB`;
  }

  private async loadDoctorData(): Promise<void> {
    const doctorUserId = this.getDoctorUserId();
    if (!doctorUserId) {
      throw new Error('Doctor session is missing.');
    }

    const [notifications, unread] = await Promise.all([
      firstValueFrom(this.api.getDoctorNotifications(doctorUserId)),
      firstValueFrom(this.api.getUnreadCount(doctorUserId)),
    ]);

    this.doctorNotifications.set(notifications);
    this.unreadCount.set(unread.unreadCount);
  }

  private async loadAdminData(): Promise<void> {
    await Promise.all([this.loadAdminNotifications(), this.loadDoctors()]);
  }

  async loadReadReceipts(notificationId: number): Promise<void> {
    this.selectedReceiptNotificationId.set(notificationId);
    this.isReceiptLoading.set(true);
    this.readReceipts.set([]);

    try {
      const rows = await firstValueFrom(this.api.getReadReceipts(notificationId));
      this.readReceipts.set(rows);
    } catch {
      this.toast.error('Failed to load seen/read doctor list.');
    } finally {
      this.isReceiptLoading.set(false);
    }
  }

  private async loadAdminNotifications(): Promise<void> {
    const rows = await firstValueFrom(this.api.getAdminNotifications());
    this.adminNotifications.set(rows);
  }

  private async loadDoctors(): Promise<void> {
    const rows = await firstValueFrom(this.api.getActiveDoctors());
    this.doctors.set(rows);
  }

  private getDoctorUserId(): number | null {
    const doctor = this.auth.currentUser();
    if (!doctor) {
      return null;
    }

    const parsed = Number(doctor.userId);
    if (!Number.isFinite(parsed) || parsed <= 0) {
      return null;
    }

    return parsed;
  }
}
