import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

import { IonicModule } from '@ionic/angular';

import { ServicesPageRoutingModule } from './services-routing.module';
import { MainLayoutComponent } from '../../components/main-layout/main-layout.component';
import { ServicesPage } from './services.page';

@NgModule({
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    IonicModule,
    ServicesPageRoutingModule,
    MainLayoutComponent
  ],
  declarations: [
    ServicesPage
  ]
})
export class ServicesPageModule {}
