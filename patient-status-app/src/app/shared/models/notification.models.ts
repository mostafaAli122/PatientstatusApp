export interface DoctorNotificationItem {
  recipientId: number;
  notificationId: number;
  title: string;
  noticeMessage: string;
  createdByName: string;
  createdAt: string;
  isRead: boolean;
  readAt: string | null;
  hasAttachment: boolean;
  attachmentCount: number;
  attachmentFileNames: string[];
}

export interface AdminNotificationItem {
  notificationId: number;
  title: string;
  noticeMessage: string;
  sendType: number;
  createdByName: string;
  createdAt: string;
  totalRecipients: number;
  readCount: number;
  hasAttachment: boolean;
  attachmentCount: number;
  attachmentFileNames: string[];
}

export interface NotificationDoctor {
  doctorUserId: number;
  doctorName: string;
  specialty: string;
}

export interface NotificationReadReceipt {
  doctorUserId: number;
  doctorName: string;
  isRead: boolean;
  readAt: string | null;
}

export interface NotificationAttachmentMetadata {
  fileName: string;
  contentType: string;
  fileSizeBytes: number;
}

export interface CreateNotificationRequest {
  title: string;
  noticeMessage: string;
  sendType: 1 | 2;
  createdByUserId: number;
  createdByName: string;
  doctorUserIds?: number[];
  attachments?: File[];
}

export interface UnreadCountResponse {
  unreadCount: number;
}
