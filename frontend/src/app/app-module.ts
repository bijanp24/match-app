import { NgModule, provideBrowserGlobalErrorListeners } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule } from '@angular/common/http';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

import { AppRoutingModule } from './app-routing-module';
import { App } from './app';
import { Home } from './components/home/home';
import { UsersListComponent } from './components/users-list/users-list';
import { MatchesList } from './components/matches-list/matches-list';
import { UserDetail } from './components/user-detail/user-detail';
import { MatchDetail } from './components/match-detail/match-detail';

@NgModule({
  declarations: [
    App,
    Home,
    UsersListComponent,
    MatchesList,
    UserDetail,
    MatchDetail
  ],
  imports: [
    BrowserModule,
    HttpClientModule,
    FormsModule,
    ReactiveFormsModule,
    AppRoutingModule
  ],
  providers: [
    provideBrowserGlobalErrorListeners()
  ],
  bootstrap: [App]
})
export class AppModule { }
