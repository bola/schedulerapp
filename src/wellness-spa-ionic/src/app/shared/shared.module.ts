import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IonicModule } from '@ionic/angular';
import { RouterModule } from '@angular/router';

import { MainLayoutComponent } from '../components/main-layout/main-layout.component';

@NgModule({
  imports: [
    CommonModule,
    IonicModule,
    RouterModule,
    MainLayoutComponent
  ],
  exports: [
    MainLayoutComponent
  ]
})
export class SharedModule { }