import { inject, Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { DoctorStatus, UpdateDoctorPresenceRequest } from '../../shared/models/consultation.models';
import { firstValueFrom } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class DoctorPresenceService {
  readonly #http = inject(HttpClient);
  readonly #base = `${environment.apiUrl}/doctors`;

  readonly currentStatus = signal<DoctorStatus>(DoctorStatus.Offline);

  async updatePresence(userId: string, doctorId: number, projectId: number, status: DoctorStatus): Promise<void> {
    const body: UpdateDoctorPresenceRequest = { userId, doctorId, projectId, status };
    await firstValueFrom(this.#http.post<void>(`${this.#base}/presence`, body));
    this.currentStatus.set(status);
  }

  async goOnline(userId: string, doctorId: number, projectId: number): Promise<void> {
    await this.updatePresence(userId, doctorId, projectId, DoctorStatus.Online);
  }

  async goOffline(userId: string, doctorId: number, projectId: number): Promise<void> {
    await this.updatePresence(userId, doctorId, projectId, DoctorStatus.Offline);
  }
}
