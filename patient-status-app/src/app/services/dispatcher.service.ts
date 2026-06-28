import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { firstValueFrom } from 'rxjs';

export interface DispatcherPatient {
  vcId: number;
  patientId: string;
  patientName: string;
  age: number;
  arrivalTime: string;
  callStatus: number;
  clinicName: string;
  lostMinutes: number;
  isPharmacy: boolean;
  isFromVida: boolean;
  mobileNumber: string;
  amount: number;
  type: string;
  statusLabel: string;
  rowClass: string;
}

@Injectable({ providedIn: 'root' })
export class DispatcherService {
  readonly #http = inject(HttpClient);

  getPending(userName: string, projectId: number): Promise<DispatcherPatient[]> {
    return firstValueFrom(
      this.#http.get<DispatcherPatient[]>(`${environment.apiUrl}/dispatcher/pending`, {
        params: { userName, projectId: projectId.toString() }
      })
    );
  }

  getReschedule(projectId: number): Promise<DispatcherPatient[]> {
    return firstValueFrom(
      this.#http.get<DispatcherPatient[]>(`${environment.apiUrl}/dispatcher/reschedule`, {
        params: { projectId: projectId.toString() }
      })
    );
  }

  viewPatient(vcId: number, actorUserId: string, projectId: number): Promise<void> {
    return firstValueFrom(
      this.#http.post<void>(`${environment.apiUrl}/dispatcher/${vcId}/view`, {
        actorUserId, projectId, oldStatus: null
      })
    );
  }

  closeView(vcId: number, actorUserId: string, projectId: number, oldStatus: number): Promise<void> {
    return firstValueFrom(
      this.#http.post<void>(`${environment.apiUrl}/dispatcher/${vcId}/close`, {
        actorUserId, projectId, oldStatus
      })
    );
  }
}
