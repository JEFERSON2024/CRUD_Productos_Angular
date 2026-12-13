import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../core/auth.service';
@Component({selector:'app-login',standalone:true,imports:[CommonModule,ReactiveFormsModule],template:`
<section class="login-card"><h1>Iniciar sesión</h1><p class="muted">Sistema de inventario · Productos</p>
<form [formGroup]="form" (ngSubmit)="entrar()"><label>Usuario<input formControlName="username" autocomplete="username"></label><small *ngIf="form.controls.username.touched && form.controls.username.invalid">Ingrese su usuario.</small>
<label>Contraseña<input type="password" formControlName="password" autocomplete="current-password"></label><small *ngIf="form.controls.password.touched && form.controls.password.invalid">La contraseña es obligatoria.</small>
<p class="error" *ngIf="error">{{error}}</p><button [disabled]="form.invalid || cargando">{{cargando?'Validando...':'Ingresar'}}</button></form><p class="hint">Demo: admin / Admin123!</p></section>`})
export class LoginComponent {
 private fb=inject(FormBuilder); private auth=inject(AuthService); private router=inject(Router);
 form=this.fb.nonNullable.group({username:['admin',Validators.required],password:['',[Validators.required,Validators.minLength(6)]]}); error=''; cargando=false;
 entrar(){if(this.form.invalid)return;this.cargando=true;this.error='';const v=this.form.getRawValue();this.auth.login(v.username,v.password).subscribe({next:()=>this.router.navigate(['/productos']),error:e=>{this.error=e.status===401?'Usuario o contraseña incorrectos.':'No fue posible conectar con el servidor.';this.cargando=false;},complete:()=>this.cargando=false});}
}
