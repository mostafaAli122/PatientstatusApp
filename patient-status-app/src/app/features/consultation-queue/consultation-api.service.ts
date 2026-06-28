import { inject, Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import {
  PendingConsultation,
  ConsultationRequest,
  AcceptConsultationRequest,
  AcceptConsultationResult,
  CompleteConsultationRequest,
  TransferToAdminRequest,
  TransferConsultationRequest,
} from '../../shared/models/consultation.models';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class ConsultationApiService {
  readonly #http = inject(HttpClient);
  readonly #base = `${environment.apiUrl}/consultations`;

  getPending(doctorUserId: string, projectId: number, sourceId: number): Observable<PendingConsultation[]> {
    return this.#http.get<PendingConsultation[]>(`${this.#base}/pending`, {
      params: { doctorUserId, projectId, sourceId }
    });
  }

  getConsultation(vcId: number, projectId: number): Observable<ConsultationRequest> {
    return this.#http.get<ConsultationRequest>(`${this.#base}/${vcId}`, {
      params: { projectId }
    });
  }

  accept(vcId: number, request: AcceptConsultationRequest): Observable<AcceptConsultationResult> {
    return this.#http.post<AcceptConsultationResult>(`${this.#base}/${vcId}/accept`, request);
  }

  complete(vcId: number, request: CompleteConsultationRequest): Observable<{ isSuccess: boolean; message: string }> {
    return this.#http.post<{ isSuccess: boolean; message: string }>(`${this.#base}/${vcId}/complete`, request);
  }

  transferToAdmin(vcId: number, request: TransferToAdminRequest): Observable<{ isSuccess: boolean; message: string }> {
    return this.#http.post<{ isSuccess: boolean; message: string }>(`${this.#base}/${vcId}/transfer-to-admin`, request);
  }

  transfer(vcId: number, request: TransferConsultationRequest): Observable<{ isSuccess: boolean; message: string }> {
    return this.#http.post<{ isSuccess: boolean; message: string }>(`${this.#base}/${vcId}/transfer`, request);
  }

  trackSession(vcId: number, sessionId: string, isEnd: boolean): Observable<void> {
    return this.#http.post<void>(`${this.#base}/${vcId}/track-session`, { sessionId, isEnd });
  }

  sendSms(mobileNumber: string, language: string, message?: string): Observable<{ sent: boolean }> {
    return this.#http.post<{ sent: boolean }>(`${this.#base}/sms`, { mobileNumber, language, message });
  }
}
