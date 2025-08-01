import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { IonicModule } from '@ionic/angular';

import { StaffPageRoutingModule } from './staff-routing.module';
import { StaffPage } from './staff.page';
import { SharedModule } from '../../shared/shared.module';
import { StaffFormModalComponent } from '../../components/staff-form-modal/staff-form-modal.component';
import { StaffScheduleModalComponent } from '../../components/staff-schedule-modal/staff-schedule-modal.component';
import { StaffServicesModalComponent } from '../../components/staff-services-modal/staff-services-modal.component';
import { StaffDetailModalComponent } from '../../components/staff-detail-modal/staff-detail-modal.component';

@NgModule({
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    IonicModule,
    StaffPageRoutingModule,
    SharedModule
  ],
  declarations: [
    StaffPage,
    StaffFormModalComponent,
    StaffScheduleModalComponent,
    StaffServicesModalComponent,
    StaffDetailModalComponent
  ]
})
export class StaffPageModule {}