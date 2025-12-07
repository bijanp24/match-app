import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { Home } from './components/home/home';
import { UsersListComponent } from './components/users-list/users-list';
import { MatchesList } from './components/matches-list/matches-list';
import { UserDetail } from './components/user-detail/user-detail';
import { MatchDetail } from './components/match-detail/match-detail';

const routes: Routes = [
  { path: '', component: Home },
  { path: 'users', component: UsersListComponent },
  { path: 'users/:id', component: UserDetail },
  { path: 'matches', component: MatchesList },
  { path: 'matches/:id', component: MatchDetail },
  { path: '**', redirectTo: '' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
