import { inject, Injectable, signal, computed } from '@angular/core';
import { ConsultationApiService } from './consultation-api.service';
import { PendingConsultation, AcceptConsultationResult } from '../../shared/models/consultation.models';
import { firstValueFrom } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class ConsultationQueueStore {
  readonly #api = inject(ConsultationApiService);

  // ── State (signals) ──────────────────────────────────────
  readonly pending      = signal<PendingConsultation[]>([]);
  readonly isLoading    = signal(false);
  readonly error        = signal<string | null>(null);
  readonly activeVcId   = signal<number | null>(null);
  readonly activeSession = signal<AcceptConsultationResult | null>(null);

  // ── Derived ──────────────────────────────────────────────
  readonly pendingCount = computed(() => this.pending().length);
  readonly pharmacyQueue = computed(() => this.pending().filter(c => c.isPharmacy));

  // ── Actions ──────────────────────────────────────────────
  async loadPending(doctorUserId: string, projectId: number, sourceId: number): Promise<void> {
    this.isLoading.set(true);
    this.error.set(null);
    try {
      const list = await firstValueFrom(this.#api.getPending(doctorUserId, projectId, sourceId));
      // Pharmacy requests shown first (mirrors legacy OrderByDescending(x => x.IsPharmacy))
      this.pending.set([...list].sort((a, b) => (b.isPharmacy ? 1 : 0) - (a.isPharmacy ? 1 : 0)));
    } catch (e: unknown) {
      this.error.set('Failed to load pending consultations.');
    } finally {
      this.isLoading.set(false);
    }
  }

  async acceptConsultation(
    vcId: number,
    doctorUserId: string,
    doctorId: number,
    doctorName: string,
    projectId: number,
    projectName: string,
    sourceId: number,
    createdBy: number | null
  ): Promise<AcceptConsultationResult> {
    const result = await firstValueFrom(
      this.#api.accept(vcId, { doctorUserId, doctorId, doctorName, projectId, projectName, sourceId, isRecall: false, createdBy })
    );
    if (result.isSuccess) {
      this.activeVcId.set(vcId);
      this.activeSession.set(result);
    }
    return result;
  }

  async completeConsultation(vcId: number, acceptedBy: string, projectId: number, appointmentNo: string,
    patientId: number, clientRequestId: string | null, isFollowUp: boolean, isFromVida: boolean): Promise<void> {
    await firstValueFrom(
      this.#api.complete(vcId, { acceptedBy, projectId, appointmentNo, patientId, clientRequestId, isFollowUp, isFromVida })
    );
    this.activeVcId.set(null);
    this.activeSession.set(null);
    this.pending.update(q => q.filter(c => c.vcId !== vcId));
  }

  async transferToAdmin(vcId: number, actorUserId: string, projectId: number, notes: string | null): Promise<void> {
    await firstValueFrom(this.#api.transferToAdmin(vcId, { actorUserId, projectId, notes }));
    this.pending.update(q => q.filter(c => c.vcId !== vcId));
  }
}
