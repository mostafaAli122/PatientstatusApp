import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { ToastService } from '../../services/toast.service';

@Component({
  selector: 'app-video-call',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="video-container">
      <div class="video-header">
        <h2>Video Consultation</h2>
        <span class="vcid">Call ID: {{ vcId }}</span>
      </div>
      <div class="video-content">
        <div class="video-area">
          <div class="video-placeholder">
            <p>Video session will appear here</p>
            <p>(Placeholder - integrate with video provider)</p>
          </div>
        </div>
        <div class="controls">
          <button (click)="endCall()" class="btn-danger">End Call</button>
          <button (click)="toggleMute()" class="btn-secondary">{{ isMuted ? 'Unmute' : 'Mute' }}</button>
          <button (click)="toggleVideo()" class="btn-secondary">{{ isVideoOn ? 'Stop Video' : 'Start Video' }}</button>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .video-container { height: 100vh; display: flex; flex-direction: column; background: #1a1a1a; }
    .video-header { background: #333; color: white; padding: 1rem; display: flex; justify-content: space-between; align-items: center; }
    h2 { margin: 0; }
    .vcid { font-size: 0.9rem; color: #ccc; }
    .video-content { flex: 1; display: flex; flex-direction: column; padding: 2rem; }
    .video-area { flex: 1; background: #000; border-radius: 8px; display: flex; align-items: center; justify-content: center; margin-bottom: 2rem; }
    .video-placeholder { text-align: center; color: #666; }
    .video-placeholder p { margin: 0.5rem 0; }
    .controls { display: flex; gap: 1rem; justify-content: center; }
    button { padding: 0.75rem 1.5rem; border: none; border-radius: 4px; cursor: pointer; font-size: 1rem; font-weight: 500; }
    .btn-danger { background: #dc3545; color: white; }
    .btn-danger:hover { background: #c82333; }
    .btn-secondary { background: #6c757d; color: white; }
    .btn-secondary:hover { background: #5a6268; }
  `]
})
export class VideoCallComponent implements OnInit {
  vcId: number = 0;
  isMuted = false;
  isVideoOn = true;

  constructor(private route: ActivatedRoute, private toast: ToastService) {}

  ngOnInit() {
    this.vcId = parseInt(this.route.snapshot.paramMap.get('vcId') || '0', 10);
    this.toast.info(`Video call started for consultation ${this.vcId}`);
  }

  toggleMute() {
    this.isMuted = !this.isMuted;
    this.toast.info(this.isMuted ? 'Microphone muted' : 'Microphone unmuted');
  }

  toggleVideo() {
    this.isVideoOn = !this.isVideoOn;
    this.toast.info(this.isVideoOn ? 'Video enabled' : 'Video disabled');
  }

  endCall() {
    this.toast.warning('Call ended');
    // Navigate back to queue
  }
}
