import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  AdminNotificationItem,
  CreateNotificationRequest,
  DoctorNotificationItem,
  NotificationAttachmentMetadata,
  NotificationDoctor,
  NotificationReadReceipt,
  UnreadCountResponse,
} from '../../shared/models/notification.models';

@Injectable({ providedIn: 'root' })
export class NotificationsApiService {
  readonly #http = inject(HttpClient);
  readonly #base = `${environment.apiUrl}/notifications`;

  getDoctorNotifications(doctorUserId: number): Observable<DoctorNotificationItem[]> {
    const params = new HttpParams().set('doctorUserId', doctorUserId);
    return this.#http.get<DoctorNotificationItem[]>(`${this.#base}/doctor`, { params });
  }

  getUnreadCount(doctorUserId: number): Observable<UnreadCountResponse> {
    const params = new HttpParams().set('doctorUserId', doctorUserId);
    return this.#http.get<UnreadCountResponse>(`${this.#base}/doctor/unread-count`, { params });
  }

  markAsRead(recipientId: number, doctorUserId: number): Observable<void> {
    return this.#http.post<void>(`${this.#base}/doctor/${recipientId}/read`, { doctorUserId });
  }

  markAllAsRead(doctorUserId: number): Observable<void> {
    return this.#http.post<void>(`${this.#base}/doctor/read-all`, { doctorUserId });
  }

  getAdminNotifications(): Observable<AdminNotificationItem[]> {
    return this.#http.get<AdminNotificationItem[]>(`${this.#base}/admin`);
  }

  getActiveDoctors(): Observable<NotificationDoctor[]> {
    return this.#http.get<NotificationDoctor[]>(`${this.#base}/admin/doctors`);
  }

  getReadReceipts(notificationId: number): Observable<NotificationReadReceipt[]> {
    return this.#http.get<NotificationReadReceipt[]>(`${this.#base}/${notificationId}/read-receipts`);
  }

  createNotification(request: CreateNotificationRequest): Observable<{ notificationId: number }> {
    const formData = new FormData();
    formData.append('title', request.title);
    formData.append('noticeMessage', request.noticeMessage);
    formData.append('sendType', String(request.sendType));
    formData.append('createdByUserId', String(request.createdByUserId));
    formData.append('createdByName', request.createdByName);

    if (request.sendType === 2 && request.doctorUserIds && request.doctorUserIds.length > 0) {
      formData.append('doctorUserIds', request.doctorUserIds.join(','));
    }

    for (const file of request.attachments ?? []) {
      formData.append('attachments', file, file.name);
    }

    return this.#http.post<{ notificationId: number }>(this.#base, formData);
  }

  getAttachments(notificationId: number, isAdmin: boolean, doctorUserId?: number): Observable<NotificationAttachmentMetadata[]> {
    let params = new HttpParams().set('isAdmin', String(isAdmin));
    if (!isAdmin && doctorUserId) {
      params = params.set('doctorUserId', doctorUserId);
    }

    return this.#http.get<NotificationAttachmentMetadata[]>(`${this.#base}/${notificationId}/attachments`, { params });
  }

  downloadAttachments(notificationId: number, isAdmin: boolean, doctorUserId?: number): Observable<Blob> {
    let params = new HttpParams().set('isAdmin', String(isAdmin));
    if (!isAdmin && doctorUserId) {
      params = params.set('doctorUserId', doctorUserId);
    }

    return this.#http.get(`${this.#base}/${notificationId}/attachments/download`, {
      params,
      responseType: 'blob',
    });
  }
}
