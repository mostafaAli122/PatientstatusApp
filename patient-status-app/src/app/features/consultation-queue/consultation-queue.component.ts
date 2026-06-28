import { Component, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ConsultationQueueStore } from './consultation-queue.store';
import { ToastService } from '../../services/toast.service';

@Component({
  selector: 'app-consultation-queue',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="queue-container">
      <div class="queue-header">
        <h2>Consultation Queue</h2>
        <button (click)="reload()" [disabled]="store.isLoading()" class="btn-reload">{{ store.isLoading() ? 'Loading...' : 'Refresh' }}</button>
      </div>
      @if (store.isLoading()) { <div class="loading">Loading consultations...</div> }
      @if (store.error()) { <div class="alert alert-error">{{ store.error() }}</div> }
      @if (store.pending().length === 0 && !store.isLoading()) { <div class="no-data">No pending consultations</div> }
      @if (store.pending().length > 0) {
        <table class="queue-table">
          <thead><tr><th>Patient Name</th><th>Clinic</th><th>Status</th><th>Actions</th></tr></thead>
          <tbody>
            @for (c of store.pending(); track c.vcId) {
              <tr>
                <td>{{ c.patientName }}</td>
                <td>{{ c.clinicName }}</td>
                <td><span class="status-badge">{{ c.isPharmacy ? 'Pharmacy' : 'Clinic' }}</span></td>
                <td><button (click)="accept(c.vcId)" class="btn-accept">Accept</button><button (click)="transferToAdmin(c.vcId)" class="btn-dispatch">Dispatch</button></td>
              </tr>
            }
          </tbody>
        </table>
      }
    </div>
  `,
  styles: [`.queue-container { padding: 2rem; max-width: 1000px; margin: 0 auto; } .queue-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 2rem; } h2 { margin: 0; color: #333; } .btn-reload { padding: 0.75rem 1.5rem; background: #28a745; color: white; border: none; border-radius: 4px; cursor: pointer; font-weight: 500; } .btn-reload:hover:not(:disabled) { background: #218838; } .btn-reload:disabled { background: #ccc; cursor: not-allowed; } .loading, .no-data { padding: 2rem; text-align: center; color: #666; font-size: 1.1rem; } .alert { padding: 1rem; border-radius: 4px; margin-bottom: 1rem; } .alert-error { background: #f8d7da; color: #721c24; border: 1px solid #f5c6cb; } .queue-table { width: 100%; border-collapse: collapse; background: white; box-shadow: 0 2px 4px rgba(0,0,0,0.1); } .queue-table thead { background: #007bff; color: white; } .queue-table th { padding: 1rem; text-align: left; font-weight: 600; } .queue-table td { padding: 1rem; border-bottom: 1px solid #eee; } .queue-table tbody tr:hover { background: #f9f9f9; } .status-badge { display: inline-block; padding: 0.25rem 0.75rem; background: #e7f3ff; color: #004085; border-radius: 20px; font-size: 0.85rem; font-weight: 500; } .btn-accept, .btn-dispatch { padding: 0.5rem 1rem; margin-right: 0.5rem; border: none; border-radius: 4px; cursor: pointer; font-size: 0.9rem; font-weight: 500; } .btn-accept { background: #28a745; color: white; } .btn-accept:hover { background: #218838; } .btn-dispatch { background: #ffc107; color: #333; } .btn-dispatch:hover { background: #e0a800; }`]
})
export class ConsultationQueueComponent implements OnInit {
  constructor(public store: ConsultationQueueStore, private toast: ToastService) {}

  ngOnInit() {
    // TODO: Replace with real user/project IDs from auth
    this.store.loadPending('doctor1', 1, 1).catch(() => this.toast.error('Failed to load queue'));
  }

  reload() {
    this.store.loadPending('doctor1', 1, 1).catch(() => this.toast.error('Failed to reload queue'));
  }

  accept(vcId: number) {
    // TODO: Replace with real user/project IDs from auth
    this.store.acceptConsultation(vcId, 'doctor1', 1, 'Dr. Smith', 1, 'Project', 1, null)
      .then(result => {
        if (result.isSuccess) this.toast.success('Consultation accepted');
        else this.toast.error(result.message || 'Failed to accept');
      })
      .catch(() => this.toast.error('Failed to accept consultation'));
  }

  transferToAdmin(vcId: number) {
    this.store.transferToAdmin(vcId, 'doctor1', 1, 'Dispatched by admin')
      .then(() => this.toast.success('Dispatched to admin'))
      .catch(() => this.toast.error('Failed to dispatch'));
  }
}
