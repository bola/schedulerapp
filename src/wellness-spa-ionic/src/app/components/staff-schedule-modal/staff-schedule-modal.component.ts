import { Component, OnInit, Input } from '@angular/core';
import { ModalController, ToastController, AlertController } from '@ionic/angular';
import { Router, ActivatedRoute } from '@angular/router';
import { Location } from '@angular/common';
import { StaffService } from '../../services/staff.service';
import { 
  Staff, 
  StaffAvailability
} from '../../interfaces/staff.interface';

interface DayOfWeek {
  name: string;
  shortName: string;
  dayIndex: number;
}

interface DateOverride {
  date: string;
  type: 'unavailable' | 'custom';
  startTime?: string;
  endTime?: string;
  notes: string;
}

interface ScheduleDay {
  dayOfWeek: number;
  isActive: boolean;
  startTime: string;
  endTime: string;
  breakStart?: string;
  breakEnd?: string;
  notes: string;
}

@Component({
  selector: 'app-staff-schedule-modal',
  templateUrl: './staff-schedule-modal.component.html',
  styleUrls: ['./staff-schedule-modal.component.scss'],
  standalone: false
})
export class StaffScheduleModalComponent implements OnInit {
  @Input() staffMember?: Staff;
  @Input() staffId?: number;

  isSubmitting = false;
  showBreaks = false;

  // Days of the week
  daysOfWeek: DayOfWeek[] = [
    { name: 'Monday', shortName: 'Mon', dayIndex: 1 },
    { name: 'Tuesday', shortName: 'Tue', dayIndex: 2 },
    { name: 'Wednesday', shortName: 'Wed', dayIndex: 3 },
    { name: 'Thursday', shortName: 'Thu', dayIndex: 4 },
    { name: 'Friday', shortName: 'Fri', dayIndex: 5 },
    { name: 'Saturday', shortName: 'Sat', dayIndex: 6 },
    { name: 'Sunday', shortName: 'Sun', dayIndex: 0 }
  ];

  // Schedule data
  weeklySchedule: ScheduleDay[] = [];
  dateOverrides: DateOverride[] = [];
  currentAvailability: StaffAvailability[] = [];

  constructor(
    private modalController: ModalController,
    private toastController: ToastController,
    private alertController: AlertController,
    private staffService: StaffService,
    private router: Router,
    private route: ActivatedRoute,
    private location: Location
  ) {}

  ngOnInit() {
    this.initializeSchedule();
    this.loadExistingSchedule();
    this.updateUrl();
  }

  private initializeSchedule() {
    // Initialize weekly schedule with default inactive days
    this.weeklySchedule = this.daysOfWeek.map(day => ({
      dayOfWeek: day.dayIndex,
      isActive: false,
      startTime: '09:00',
      endTime: '17:00',
      breakStart: '12:00',
      breakEnd: '13:00',
      notes: ''
    }));
  }


  private async loadExistingSchedule() {
    if (!this.staffMember && !this.staffId) return;

    const staffIdToUse = this.staffMember?.staffId || this.staffId;
    if (!staffIdToUse) return;

    try {
      this.staffService.getStaffSchedule(staffIdToUse)
        .subscribe({
          next: (availability) => {
            this.currentAvailability = availability || [];
            this.populateScheduleFromAvailability();
          },
          error: (error) => {
            console.error('Error loading staff schedule:', error);
            this.showToast('Error loading current schedule', 'warning');
          }
        });
    } catch (error) {
      console.error('Error in loadExistingSchedule:', error);
    }
  }

  private populateScheduleFromAvailability() {
    // Convert StaffAvailability array to our schedule format
    this.currentAvailability.forEach(avail => {
      const scheduleDay = this.weeklySchedule.find(day => day.dayOfWeek === avail.dayOfWeek);
      if (scheduleDay) {
        scheduleDay.isActive = avail.isAvailable;
        scheduleDay.startTime = avail.startTime;
        scheduleDay.endTime = avail.endTime;
        scheduleDay.notes = avail.notes;
      }

      // Handle specific date overrides
      if (avail.specificDate) {
        this.dateOverrides.push({
          date: avail.specificDate,
          type: avail.isAvailable ? 'custom' : 'unavailable',
          startTime: avail.isAvailable ? avail.startTime : undefined,
          endTime: avail.isAvailable ? avail.endTime : undefined,
          notes: avail.notes
        });
      }
    });
  }

  // Day management methods
  isDayActive(dayIndex: number): boolean {
    const day = this.weeklySchedule.find(d => d.dayOfWeek === this.daysOfWeek[dayIndex].dayIndex);
    return day?.isActive || false;
  }

  toggleDay(dayIndex: number, isActive: boolean) {
    const dayOfWeek = this.daysOfWeek[dayIndex].dayIndex;
    const day = this.weeklySchedule.find(d => d.dayOfWeek === dayOfWeek);
    if (day) {
      day.isActive = isActive;
    }
  }

  // Time management methods
  getStartTime(dayIndex: number): string {
    const dayOfWeek = this.daysOfWeek[dayIndex].dayIndex;
    const day = this.weeklySchedule.find(d => d.dayOfWeek === dayOfWeek);
    return day?.startTime || '09:00';
  }

  getStartTimeIso(dayIndex: number): string {
    const timeString = this.getStartTime(dayIndex);
    const isoString = this.timeToIso(timeString);
    console.log(`Start time for day ${dayIndex}: ${timeString} -> ${isoString}`);
    return isoString;
  }

  updateStartTime(dayIndex: number, time: string) {
    const dayOfWeek = this.daysOfWeek[dayIndex].dayIndex;
    const day = this.weeklySchedule.find(d => d.dayOfWeek === dayOfWeek);
    if (day && time) {
      // For HTML5 time input, the value is already in HH:MM format
      day.startTime = time;
    }
  }

  getEndTime(dayIndex: number): string {
    const dayOfWeek = this.daysOfWeek[dayIndex].dayIndex;
    const day = this.weeklySchedule.find(d => d.dayOfWeek === dayOfWeek);
    return day?.endTime || '17:00';
  }

  getEndTimeIso(dayIndex: number): string {
    const timeString = this.getEndTime(dayIndex);
    return this.timeToIso(timeString);
  }

  updateEndTime(dayIndex: number, time: string) {
    const dayOfWeek = this.daysOfWeek[dayIndex].dayIndex;
    const day = this.weeklySchedule.find(d => d.dayOfWeek === dayOfWeek);
    if (day && time) {
      // For HTML5 time input, the value is already in HH:MM format
      day.endTime = time;
    }
  }

  // Break time methods
  getBreakStart(dayIndex: number): string {
    const dayOfWeek = this.daysOfWeek[dayIndex].dayIndex;
    const day = this.weeklySchedule.find(d => d.dayOfWeek === dayOfWeek);
    return day?.breakStart || '12:00';
  }

  getBreakStartIso(dayIndex: number): string {
    const timeString = this.getBreakStart(dayIndex);
    return this.timeToIso(timeString);
  }

  updateBreakStart(dayIndex: number, time: string) {
    const dayOfWeek = this.daysOfWeek[dayIndex].dayIndex;
    const day = this.weeklySchedule.find(d => d.dayOfWeek === dayOfWeek);
    if (day && time) {
      day.breakStart = time;
    }
  }

  getBreakEnd(dayIndex: number): string {
    const dayOfWeek = this.daysOfWeek[dayIndex].dayIndex;
    const day = this.weeklySchedule.find(d => d.dayOfWeek === dayOfWeek);
    return day?.breakEnd || '13:00';
  }

  getBreakEndIso(dayIndex: number): string {
    const timeString = this.getBreakEnd(dayIndex);
    return this.timeToIso(timeString);
  }

  updateBreakEnd(dayIndex: number, time: string) {
    const dayOfWeek = this.daysOfWeek[dayIndex].dayIndex;
    const day = this.weeklySchedule.find(d => d.dayOfWeek === dayOfWeek);
    if (day && time) {
      day.breakEnd = time;
    }
  }

  // Notes methods
  getDayNotes(dayIndex: number): string {
    const dayOfWeek = this.daysOfWeek[dayIndex].dayIndex;
    const day = this.weeklySchedule.find(d => d.dayOfWeek === dayOfWeek);
    return day?.notes || '';
  }

  updateDayNotes(dayIndex: number, notes: string) {
    const dayOfWeek = this.daysOfWeek[dayIndex].dayIndex;
    const day = this.weeklySchedule.find(d => d.dayOfWeek === dayOfWeek);
    if (day) {
      day.notes = notes;
    }
  }

  // Quick action methods
  applyToAllDays() {
    const mondaySchedule = this.weeklySchedule.find(d => d.dayOfWeek === 1);
    if (!mondaySchedule) return;

    this.weeklySchedule.forEach(day => {
      if (day.dayOfWeek !== 1) { // Don't modify Monday itself
        day.isActive = mondaySchedule.isActive;
        day.startTime = mondaySchedule.startTime;
        day.endTime = mondaySchedule.endTime;
        day.breakStart = mondaySchedule.breakStart;
        day.breakEnd = mondaySchedule.breakEnd;
        // Don't copy notes - they might be day-specific
      }
    });

    this.showToast('Monday schedule applied to all days', 'success');
  }

  setBusinessHours() {
    this.weeklySchedule.forEach((day, index) => {
      // Set Monday-Friday as active, weekends as inactive
      if (day.dayOfWeek >= 1 && day.dayOfWeek <= 5) {
        day.isActive = true;
        day.startTime = '09:00';
        day.endTime = '17:00';
        day.breakStart = '12:00';
        day.breakEnd = '13:00';
      } else {
        day.isActive = false;
      }
    });

    this.showToast('Standard business hours (9 AM - 5 PM, Mon-Fri) applied', 'success');
  }

  async clearAllSchedule() {
    const alert = await this.alertController.create({
      header: 'Clear Schedule',
      message: 'Are you sure you want to clear all schedule data? This cannot be undone.',
      buttons: [
        {
          text: 'Cancel',
          role: 'cancel'
        },
        {
          text: 'Clear',
          role: 'destructive',
          handler: () => {
            this.weeklySchedule.forEach(day => {
              day.isActive = false;
              day.notes = '';
            });
            this.dateOverrides = [];
            this.showToast('Schedule cleared', 'success');
          }
        }
      ]
    });

    await alert.present();
  }

  toggleBreaks() {
    this.showBreaks = !this.showBreaks;
  }

  // Date override methods
  addDateOverride() {
    this.dateOverrides.push({
      date: new Date().toISOString(),
      type: 'unavailable',
      notes: ''
    });
  }

  removeOverride(index: number) {
    this.dateOverrides.splice(index, 1);
  }

  updateOverrideDate(index: number, date: string) {
    if (this.dateOverrides[index]) {
      this.dateOverrides[index].date = date;
    }
  }

  updateOverrideType(index: number, type: 'unavailable' | 'custom') {
    if (this.dateOverrides[index]) {
      this.dateOverrides[index].type = type;
      if (type === 'unavailable') {
        this.dateOverrides[index].startTime = undefined;
        this.dateOverrides[index].endTime = undefined;
      } else {
        this.dateOverrides[index].startTime = '09:00';
        this.dateOverrides[index].endTime = '17:00';
      }
    }
  }

  getOverrideStartTimeIso(index: number): string {
    const override = this.dateOverrides[index];
    const timeString = override?.startTime || '09:00';
    return this.timeToIso(timeString);
  }

  getOverrideEndTimeIso(index: number): string {
    const override = this.dateOverrides[index];
    const timeString = override?.endTime || '17:00';
    return this.timeToIso(timeString);
  }

  updateOverrideStartTime(index: number, time: string) {
    if (this.dateOverrides[index] && time) {
      this.dateOverrides[index].startTime = time;
    }
  }

  updateOverrideEndTime(index: number, time: string) {
    if (this.dateOverrides[index] && time) {
      this.dateOverrides[index].endTime = time;
    }
  }

  updateOverrideNotes(index: number, notes: string) {
    if (this.dateOverrides[index]) {
      this.dateOverrides[index].notes = notes;
    }
  }

  // Summary calculations
  getTotalWeeklyHours(): number {
    let totalHours = 0;
    this.weeklySchedule.forEach(day => {
      if (day.isActive) {
        const startHour = this.parseTime(day.startTime);
        const endHour = this.parseTime(day.endTime);
        let dailyHours = endHour - startHour;
        
        // Subtract break time if breaks are configured
        if (this.showBreaks && day.breakStart && day.breakEnd) {
          const breakStart = this.parseTime(day.breakStart);
          const breakEnd = this.parseTime(day.breakEnd);
          dailyHours -= (breakEnd - breakStart);
        }
        
        totalHours += Math.max(0, dailyHours);
      }
    });
    return Math.round(totalHours * 100) / 100; // Round to 2 decimal places
  }

  getWorkingDaysCount(): number {
    return this.weeklySchedule.filter(day => day.isActive).length;
  }

  getAverageDailyHours(): number {
    const workingDays = this.getWorkingDaysCount();
    if (workingDays === 0) return 0;
    
    const totalHours = this.getTotalWeeklyHours();
    return Math.round((totalHours / workingDays) * 100) / 100;
  }

  // Utility methods
  private formatTime(timeString: string): string {
    // Convert various time formats to HH:MM format
    if (!timeString) return '09:00';
    
    try {
      // Check if it's an ISO datetime string
      if (timeString.includes('T')) {
        const date = new Date(timeString);
        const hours = date.getHours().toString().padStart(2, '0');
        const minutes = date.getMinutes().toString().padStart(2, '0');
        return `${hours}:${minutes}`;
      }
      
      // If it's already in HH:MM format, return as is
      if (timeString.match(/^\d{2}:\d{2}$/)) {
        return timeString;
      }
      
      // Try to parse as date
      const date = new Date(timeString);
      const hours = date.getHours().toString().padStart(2, '0');
      const minutes = date.getMinutes().toString().padStart(2, '0');
      return `${hours}:${minutes}`;
    } catch {
      // If all parsing fails, return the original string or default
      return timeString.match(/^\d{2}:\d{2}$/) ? timeString : '09:00';
    }
  }

  private timeToIso(timeString: string): string {
    // Convert HH:MM format to ISO datetime string for ion-datetime
    if (!timeString || !timeString.includes(':')) {
      timeString = '09:00'; // Default fallback
    }
    
    // Create a date for today with the specified time
    const today = new Date();
    const [hours, minutes] = timeString.split(':').map(Number);
    
    // Validate hours and minutes
    const validHours = Math.max(0, Math.min(23, hours || 9));
    const validMinutes = Math.max(0, Math.min(59, minutes || 0));
    
    today.setHours(validHours, validMinutes, 0, 0);
    return today.toISOString();
  }

  private parseTime(timeString: string): number {
    // Convert HH:MM to decimal hours
    const [hours, minutes] = timeString.split(':').map(Number);
    return hours + (minutes / 60);
  }

  private getDayName(dayOfWeek: number): string {
    const dayNames = ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday'];
    return dayNames[dayOfWeek] || `Day ${dayOfWeek}`;
  }

  // Form submission
  async onSubmit() {
    this.isSubmitting = true;

    try {
      const staffIdToUse = this.staffMember?.staffId || this.staffId;
      if (!staffIdToUse) {
        throw new Error('No staff ID available');
      }

      // Convert our schedule format to StaffAvailability format
      const availabilityUpdates = this.convertToStaffAvailability();
      
      console.log('Saving schedule for staff ID:', staffIdToUse);
      console.log('Schedule data:', availabilityUpdates);

      // Try bulk update first, if it fails, fall back to individual updates
      try {
        await this.staffService.updateStaffScheduleBulk(staffIdToUse, availabilityUpdates).toPromise();
        console.log('Bulk schedule update successful');
      } catch (bulkError) {
        console.warn('Bulk update failed, trying individual updates:', bulkError);
        
        // Fall back to individual updates with better error handling
        let successCount = 0;
        const errors = [];
        
        for (let i = 0; i < availabilityUpdates.length; i++) {
          try {
            await this.staffService.updateStaffSchedule(staffIdToUse, availabilityUpdates[i]).toPromise();
            successCount++;
            console.log(`Successfully updated schedule for day ${availabilityUpdates[i].dayOfWeek}`);
          } catch (individualError) {
            console.error(`Failed to update schedule for day ${availabilityUpdates[i].dayOfWeek}:`, individualError);
            const errorMessage = individualError instanceof Error ? individualError.message : 'Unknown error';
            errors.push(`Day ${this.getDayName(availabilityUpdates[i].dayOfWeek)}: ${errorMessage}`);
          }
        }
        
        if (errors.length > 0) {
          throw new Error(`Some schedule updates failed:\n${errors.join('\n')}`);
        }
        
        console.log(`Individual updates successful: ${successCount}/${availabilityUpdates.length}`);
      }

      await this.showToast('Schedule updated successfully', 'success');
      this.clearUrl();
      await this.modalController.dismiss(true, 'save');

    } catch (error) {
      console.error('Error saving schedule:', error);
      const errorMessage = error instanceof Error ? error.message : 'Error saving schedule. Please try again.';
      await this.showToast(errorMessage, 'danger');
    } finally {
      this.isSubmitting = false;
    }
  }

  private convertToStaffAvailability(): StaffAvailability[] {
    const availabilityList: StaffAvailability[] = [];

    // Add weekly schedule
    this.weeklySchedule.forEach(day => {
      const availability = {
        availabilityId: 0, // Will be set by backend
        staffId: this.staffMember?.staffId || this.staffId || 0,
        dayOfWeek: day.dayOfWeek,
        startTime: day.isActive ? day.startTime : '',
        endTime: day.isActive ? day.endTime : '',
        isAvailable: day.isActive,
        notes: day.notes || '',
        // Audit fields will be set by backend
        status: 1,
        createdOn: new Date().toISOString(),
        createdBy: '',
        modifiedOn: new Date().toISOString(),
        modifiedBy: ''
      };
      
      console.log(`Converting day ${this.getDayName(day.dayOfWeek)}:`, {
        dayOfWeek: day.dayOfWeek,
        isActive: day.isActive,
        startTime: day.startTime,
        endTime: day.endTime,
        notes: day.notes
      });
      
      availabilityList.push(availability);
    });

    // Add date overrides
    this.dateOverrides.forEach(override => {
      availabilityList.push({
        availabilityId: 0,
        staffId: this.staffMember?.staffId || this.staffId || 0,
        dayOfWeek: 0, // Not used for specific dates
        startTime: override.startTime || '',
        endTime: override.endTime || '',
        isAvailable: override.type === 'custom',
        specificDate: override.date,
        notes: override.notes,
        status: 1,
        createdOn: new Date().toISOString(),
        createdBy: '',
        modifiedOn: new Date().toISOString(),
        modifiedBy: ''
      });
    });

    return availabilityList;
  }

  // URL Management
  private updateUrl() {
    if (this.staffMember?.staffId) {
      // Update URL without navigating to reflect the modal state
      const currentUrl = this.router.url.split('?')[0];
      const newUrl = `${currentUrl}?action=schedule&staffId=${this.staffMember.staffId}`;
      this.location.replaceState(newUrl);
    }
  }

  private clearUrl() {
    // Remove query parameters when modal closes
    const currentUrl = this.router.url.split('?')[0];
    this.location.replaceState(currentUrl);
  }

  // Modal actions
  async dismiss() {
    this.clearUrl();
    await this.modalController.dismiss(null, 'cancel');
  }

  private async showToast(message: string, color: string = 'primary') {
    const toast = await this.toastController.create({
      message,
      duration: 3000,
      color,
      position: 'bottom'
    });
    await toast.present();
  }
}