import { Component, OnInit, OnDestroy, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../core/auth/auth.service';
import { DispatcherService, DispatcherPatient } from '../../services/dispatcher.service';
import { ToastService } from '../../services/toast.service';

@Component({
  selector: 'app-dispatcher',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="page">
      <!-- Top Header -->
      <div id="page_top" class="section-body">
        <div class="container-fluid">
          <div class="page-header">
            <div class="left">
              <h4 class="logo-txt">DISPATCHER PAGE</h4>
            </div>
            <div class="right">
              <span class="filter-btn" (click)="toggleFilter()">
                <i class="filter-icon">⊞</i> Filter
              </span>
              <div class="user-menu">
                <span class="user-icon" (click)="toggleUserMenu()">👤</span>
                @if (userMenuOpen()) {
                  <div class="dropdown-menu">
                    <a class="dropdown-item" (click)="logout()">Sign out</a>
                  </div>
                }
              </div>
            </div>
          </div>

          <!-- Filter panel -->
          @if (filterOpen()) {
            <div class="filter-panel">
              <div class="filter-row">
                <label>File Number</label>
                <input type="text" [(ngModel)]="filterFileNumber" class="filter-input" placeholder="File number..." />
              </div>
              <div class="filter-row">
                <label>Patient Name</label>
                <input type="text" [(ngModel)]="filterPatientName" class="filter-input" placeholder="Patient name..." />
              </div>
              <div class="filter-row">
                <label>Clinic Name</label>
                <input type="text" [(ngModel)]="filterClinic" class="filter-input" placeholder="Clinic name..." />
              </div>
              <div class="filter-actions">
                <button (click)="applyFilter()" class="btn-primary">Apply</button>
                <button (click)="clearFilter()" class="btn-secondary">Clear</button>
              </div>
            </div>
          }

          <!-- Loading spinner -->
          @if (isLoading()) {
            <div class="page-loader">
              <div class="loader-spinner"></div>
            </div>
          }

          <!-- Main content -->
          <div class="container-fluid">
            <div class="row clearfix row-deck">
              <div class="pat-div card">
                <div class="card-body">
                  <!-- Tabs -->
                  <ul class="nav-tabs">
                    <li>
                      <a class="tab-link" [class.active]="activeTab() === 'normal'" (click)="setTab('normal')">
                        Normal (<span>{{ normalCount() }}</span>)
                      </a>
                    </li>
                    <li>
                      <a class="tab-link" [class.active]="activeTab() === 'schedule'" (click)="setTab('schedule')">
                        Schedule (<span>{{ scheduleCount() }}</span>)
                      </a>
                    </li>
                    <li>
                      <a class="tab-link" [class.active]="activeTab() === 'reschedule'" (click)="setTab('reschedule')">
                        Reschedule (<span>{{ reschedulePatients().length }}</span>)
                      </a>
                    </li>
                  </ul>

                  <!-- Normal Tab -->
                  @if (activeTab() === 'normal') {
                    <div class="tab-content">
                      <div class="table-responsive">
                        <table class="queue-table">
                          <thead>
                            <tr>
                              <th></th><th>ID</th><th>Patient ID</th><th>Name</th><th>Age</th>
                              <th>Arrival Time</th><th>Status</th><th>ClinicName</th><th>Lost(Min)</th><th>Type</th><th>Confirmation</th>
                            </tr>
                          </thead>
                          <tbody>
                            @for (p of filteredNormal(); track p.vcId) {
                              <tr [class]="p.rowClass">
                                <td>
                                  <a class="eye-btn" (click)="viewPatient(p)" title="View">👁</a>
                                </td>
                                <td>{{ p.vcId }}</td>
                                <td>{{ p.patientId }}</td>
                                <td>{{ p.patientName }}</td>
                                <td>{{ p.age }}</td>
                                <td>{{ p.arrivalTime }}</td>
                                <td>{{ p.statusLabel }}</td>
                                <td>{{ p.clinicName }}</td>
                                <td>{{ p.lostMinutes }}</td>
                                <td>{{ p.isPharmacy ? 'Pharmacy' : 'Normal' }}</td>
                                <td>-</td>
                              </tr>
                            }
                            @if (filteredNormal().length === 0) {
                              <tr><td colspan="11" class="no-data">No normal patients</td></tr>
                            }
                          </tbody>
                        </table>
                      </div>
                    </div>
                  }

                  <!-- Schedule Tab -->
                  @if (activeTab() === 'schedule') {
                    <div class="tab-content">
                      <div class="table-responsive">
                        <table class="queue-table">
                          <thead>
                            <tr>
                              <th></th><th>ID</th><th>Patient ID</th><th>Name</th><th>Age</th>
                              <th>Arrival Time</th><th>Status</th><th>ClinicName</th><th>Lost(Min)</th><th>Type</th><th>Confirmation</th>
                            </tr>
                          </thead>
                          <tbody>
                            @for (p of filteredSchedule(); track p.vcId) {
                              <tr [class]="p.rowClass">
                                <td>
                                  <a class="eye-btn" (click)="viewPatient(p)" title="View">👁</a>
                                </td>
                                <td>{{ p.vcId }}</td>
                                <td>{{ p.patientId }}</td>
                                <td>{{ p.patientName }}</td>
                                <td>{{ p.age }}</td>
                                <td>{{ p.arrivalTime }}</td>
                                <td>{{ p.statusLabel }}</td>
                                <td>{{ p.clinicName }}</td>
                                <td>{{ p.lostMinutes }}</td>
                                <td>Schedule</td>
                                <td>
                                  @if (p.callStatus === 1) {
                                    <button class="btn-warn" (click)="confirmSchedule(p)">Confirm / Cancel</button>
                                  } @else { - }
                                </td>
                              </tr>
                            }
                            @if (filteredSchedule().length === 0) {
                              <tr><td colspan="11" class="no-data">No scheduled patients</td></tr>
                            }
                          </tbody>
                        </table>
                      </div>
                    </div>
                  }

                  <!-- Reschedule Tab -->
                  @if (activeTab() === 'reschedule') {
                    <div class="tab-content">
                      <div class="table-responsive">
                        <table class="queue-table">
                          <thead>
                            <tr>
                              <th></th><th>ID</th><th>Patient ID</th><th>Name</th><th>Age</th>
                              <th>Arrival Time</th><th>Status</th><th>ClinicName</th><th>Lost(Min)</th><th>Type</th><th>Action</th>
                            </tr>
                          </thead>
                          <tbody>
                            @for (p of reschedulePatients(); track p.vcId) {
                              <tr [class]="p.rowClass">
                                <td>
                                  <a class="eye-btn" (click)="viewPatient(p)" title="View">👁</a>
                                </td>
                                <td>{{ p.vcId }}</td>
                                <td>{{ p.patientId }}</td>
                                <td>{{ p.patientName }}</td>
                                <td>{{ p.age }}</td>
                                <td>{{ p.arrivalTime }}</td>
                                <td>{{ p.statusLabel }}</td>
                                <td>{{ p.clinicName }}</td>
                                <td>{{ p.lostMinutes }}</td>
                                <td>Reschedule</td>
                                <td>-</td>
                              </tr>
                            }
                            @if (reschedulePatients().length === 0) {
                              <tr><td colspan="11" class="no-data">No rescheduled patients</td></tr>
                            }
                          </tbody>
                        </table>
                      </div>
                    </div>
                  }

                </div>
              </div>
            </div>
          </div>

        </div>
      </div>
    </div>
  `,
  styles: [`
    .page { min-height: 100vh; background: #f5f5f5; }
    .section-body { padding: 0; }
    .container-fluid { padding: 0 1.5rem; }
    .page-header { display: flex; justify-content: space-between; align-items: center; padding: 1rem 0; background: #fff; margin-bottom: 1rem; border-bottom: 1px solid #e0e0e0; padding: 0.75rem 1.5rem; }
    .logo-txt { margin: 0; font-size: 1.2rem; font-weight: 700; color: #222; letter-spacing: 1px; }
    .right { display: flex; align-items: center; gap: 1.5rem; }
    .filter-btn { cursor: pointer; font-size: 0.95rem; color: #333; display: flex; align-items: center; gap: 0.4rem; }
    .filter-icon { font-size: 1rem; }
    .user-menu { position: relative; }
    .user-icon { cursor: pointer; font-size: 1.3rem; }
    .dropdown-menu { position: absolute; right: 0; top: 2rem; background: #fff; border: 1px solid #ddd; border-radius: 4px; box-shadow: 0 4px 12px rgba(0,0,0,0.15); z-index: 100; min-width: 140px; }
    .dropdown-item { display: block; padding: 0.6rem 1rem; cursor: pointer; font-size: 0.9rem; color: #333; }
    .dropdown-item:hover { background: #f5f5f5; }
    .filter-panel { background: #fff; padding: 1.5rem; border-radius: 4px; margin-bottom: 1rem; box-shadow: 0 2px 8px rgba(0,0,0,0.08); display: flex; gap: 1.5rem; flex-wrap: wrap; align-items: flex-end; }
    .filter-row { display: flex; flex-direction: column; gap: 0.4rem; }
    .filter-row label { font-size: 0.85rem; color: #555; font-weight: 500; }
    .filter-input { padding: 0.5rem 0.75rem; border: 1px solid #ddd; border-radius: 4px; font-size: 0.9rem; outline: none; }
    .filter-input:focus { border-color: #ed1b2b; }
    .filter-actions { display: flex; gap: 0.5rem; align-items: flex-end; }
    .page-loader { position: fixed; top: 0; left: 0; width: 100vw; height: 100vh; background: rgba(255,255,255,0.7); z-index: 999; display: flex; align-items: center; justify-content: center; }
    .loader-spinner { width: 48px; height: 48px; border: 5px solid #ddd; border-top-color: #ed1b2b; border-radius: 50%; animation: spin 0.8s linear infinite; }
    @keyframes spin { to { transform: rotate(360deg); } }
    .pat-div { background: #fff; border-radius: 4px; box-shadow: 0 1px 4px rgba(0,0,0,0.1); margin-bottom: 2rem; }
    .card-body { padding: 1.5rem; }
    .nav-tabs { display: flex; list-style: none; margin: 0 0 1.5rem 0; padding: 0; border-bottom: 2px solid #dee2e6; gap: 0; }
    .nav-tabs li { margin: 0; }
    .tab-link { display: block; padding: 0.65rem 1.25rem; text-decoration: none; color: #555; font-size: 0.95rem; border-bottom: 2px solid transparent; margin-bottom: -2px; cursor: pointer; transition: color 0.2s; }
    .tab-link.active { color: #ed1b2b; border-bottom-color: #ed1b2b; font-weight: 600; }
    .tab-link:hover:not(.active) { color: #333; }
    .table-responsive { overflow-x: auto; }
    .queue-table { width: 100%; border-collapse: collapse; font-size: 0.9rem; }
    .queue-table thead tr { background: transparent; }
    .queue-table th { padding: 0.75rem 1rem; text-align: left; font-weight: 600; color: #555; border-bottom: 2px solid #dee2e6; font-size: 0.8rem; text-transform: uppercase; letter-spacing: 0.5px; white-space: nowrap; }
    .queue-table td { padding: 0.75rem 1rem; border-bottom: 1px solid #eee; vertical-align: middle; }
    .greenrow { background: #d4edda; }
    .greenrow:hover { background: #c3e6cb; }
    .redrow { background: #f8d7da; }
    .redrow:hover { background: #f5c6cb; }
    .warningrow { background: #fff3cd; }
    .warningrow:hover { background: #ffeaa7; }
    .eye-btn { cursor: pointer; color: #17a2b8; font-size: 1rem; text-decoration: none; }
    .eye-btn:hover { color: #0a6374; }
    .no-data { text-align: center; color: #999; padding: 2rem; font-size: 0.95rem; }
    .btn-primary { padding: 0.5rem 1.25rem; background: #ed1b2b; color: #fff; border: none; border-radius: 4px; cursor: pointer; font-size: 0.9rem; font-weight: 500; }
    .btn-primary:hover { background: #c0001e; }
    .btn-secondary { padding: 0.5rem 1.25rem; background: #6c757d; color: #fff; border: none; border-radius: 4px; cursor: pointer; font-size: 0.9rem; }
    .btn-warn { padding: 0.4rem 0.9rem; background: #ffc107; color: #333; border: none; border-radius: 4px; cursor: pointer; font-size: 0.85rem; }
    .btn-warn:hover { background: #e0a800; }
  `]
})
export class DispatcherComponent implements OnInit, OnDestroy {
  activeTab = signal<'normal' | 'schedule' | 'reschedule'>('normal');
  isLoading = signal(false);
  filterOpen = signal(false);
  userMenuOpen = signal(false);

  pendingPatients = signal<DispatcherPatient[]>([]);
  reschedulePatients = signal<DispatcherPatient[]>([]);

  filterFileNumber = '';
  filterPatientName = '';
  filterClinic = '';

  private activeFilters = { fileNumber: '', patientName: '', clinic: '' };
  private refreshInterval?: ReturnType<typeof setInterval>;

  normalPatients = computed(() => this.pendingPatients().filter(p => !p.isFromVida));
  schedulePatients = computed(() => this.pendingPatients().filter(p => p.isFromVida));
  normalCount = computed(() => this.normalPatients().length);
  scheduleCount = computed(() => this.schedulePatients().length);

  filteredNormal = computed(() => this.applyFilters(this.normalPatients()));
  filteredSchedule = computed(() => this.applyFilters(this.schedulePatients()));

  constructor(
    private auth: AuthService,
    private dispatcher: DispatcherService,
    private toast: ToastService
  ) {}

  ngOnInit(): void {
    this.auth.restoreAdminSession();
    this.loadData();
    // Auto-refresh every 30 seconds like the original
    this.refreshInterval = setInterval(() => this.loadData(), 30000);
  }

  ngOnDestroy(): void {
    if (this.refreshInterval) clearInterval(this.refreshInterval);
  }

  async loadData(): Promise<void> {
    this.isLoading.set(true);
    const admin = this.auth.currentAdmin();
    const projectId = 1; // TODO: get from admin session/config

    try {
      const [pending, reschedule] = await Promise.all([
        this.dispatcher.getPending(admin?.userName ?? '', projectId),
        this.dispatcher.getReschedule(projectId)
      ]);
      this.pendingPatients.set(pending);
      this.reschedulePatients.set(reschedule);
    } catch {
      this.toast.error('Failed to load dispatcher data');
    } finally {
      this.isLoading.set(false);
    }
  }

  setTab(tab: 'normal' | 'schedule' | 'reschedule'): void {
    this.activeTab.set(tab);
  }

  toggleFilter(): void {
    this.filterOpen.update(v => !v);
  }

  toggleUserMenu(): void {
    this.userMenuOpen.update(v => !v);
  }

  applyFilter(): void {
    this.activeFilters = {
      fileNumber: this.filterFileNumber.toLowerCase(),
      patientName: this.filterPatientName.toLowerCase(),
      clinic: this.filterClinic.toLowerCase()
    };
  }

  clearFilter(): void {
    this.filterFileNumber = '';
    this.filterPatientName = '';
    this.filterClinic = '';
    this.activeFilters = { fileNumber: '', patientName: '', clinic: '' };
  }

  private applyFilters(patients: DispatcherPatient[]): DispatcherPatient[] {
    return patients.filter(p => {
      const matchFile = !this.activeFilters.fileNumber || p.patientId.toLowerCase().includes(this.activeFilters.fileNumber);
      const matchName = !this.activeFilters.patientName || p.patientName.toLowerCase().includes(this.activeFilters.patientName);
      const matchClinic = !this.activeFilters.clinic || p.clinicName.toLowerCase().includes(this.activeFilters.clinic);
      return matchFile && matchName && matchClinic;
    });
  }

  async viewPatient(patient: DispatcherPatient): Promise<void> {
    const admin = this.auth.currentAdmin();
    try {
      await this.dispatcher.viewPatient(patient.vcId, admin?.userId ?? '', 1);
      this.toast.info(`Viewing patient: ${patient.patientName}`);
    } catch {
      this.toast.error('Failed to open patient view');
    }
  }

  confirmSchedule(patient: DispatcherPatient): void {
    this.toast.info(`Schedule confirmation for ${patient.patientName} - not yet implemented`);
  }

  logout(): void {
    this.auth.logout();
  }
}
