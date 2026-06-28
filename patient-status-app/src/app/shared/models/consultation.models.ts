/** Maps to PatientStatusApp.Domain.Consultations.CallStatus */
export enum CallStatus {
  Pending             = 1,
  AcceptByDoctor      = 2,
  OnCall              = 3,
  CompletedWithCharge = 4,
  EndByDoctor         = 5,
  EndByPatient        = 6,
  NoAnswer            = 7,
  CancelByPatient     = 8,
  TransferToDispatcher = 13,
  RequestDeleted      = 20
}

/** Maps to PatientStatusApp.Domain.Doctors.DoctorStatus */
export enum DoctorStatus {
  Offline = 0,
  Online  = 1,
  Idle    = 2,
  OnCall  = 3
}

export interface PendingConsultation {
  vcId: number;
  patientId: number;
  patientName: string;
  serviceId: number;
  clinicName: string;
  status: CallStatus;
  isPharmacy: boolean;
  createdOn: string;
}

export interface ConsultationRequest {
  vcId: number;
  patientId: number;
  patientName: string;
  serviceId: number;
  clinicName: string;
  projectId: number;
  appointmentNo: string | null;
  status: CallStatus;
  acceptedBy: string | null;
  openSessionId: string | null;
  preferredLanguage: string;
  isFollowUp: boolean;
  isFromVida: boolean;
  clientRequestId: string | null;
  paidAmount: number;
}

export interface AcceptConsultationRequest {
  doctorUserId: string;
  doctorId: number;
  doctorName: string;
  projectId: number;
  projectName: string;
  sourceId: number;
  isRecall: boolean;
  createdBy: number | null;
}

export interface AcceptConsultationResult {
  isSuccess: boolean;
  message: string;
  sessionId: string | null;
  doctorToken: string | null;
  patientToken: string | null;
}

export interface CompleteConsultationRequest {
  acceptedBy: string;
  projectId: number;
  appointmentNo: string;
  patientId: number;
  clientRequestId: string | null;
  isFollowUp: boolean;
  isFromVida: boolean;
}

export interface TransferToAdminRequest {
  actorUserId: string;
  projectId: number;
  notes: string | null;
}

export interface TransferConsultationRequest {
  targetServiceId: number;
  originClinicId: number;
  actorDoctorId: string;
  projectId: number;
  notes: string | null;
}

export interface UpdateDoctorPresenceRequest {
  userId: string;
  doctorId: number;
  projectId: number;
  status: DoctorStatus;
}
