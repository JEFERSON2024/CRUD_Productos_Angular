import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Producto, ProductoEntrada, ProductoService } from '../../core/producto.service';
import { AuthService } from '../../core/auth.service';
import { Router } from '@angular/router';
@Component({selector:'app-productos',standalone:true,imports:[CommonModule,ReactiveFormsModule],template:`
<header class="topbar"><div><strong>Inventario</strong><span>Gestión de productos</span></div><button class="secondary" (click)="salir()">Cerrar sesión</button></header>
<main class="container"><div class="heading"><div><h1>Productos</h1><p class="muted">Registra, consulta, actualiza y elimina productos.</p></div><button (click)="nuevo()">+ Nuevo producto</button></div>
<div class="alert" *ngIf="mensaje">{{mensaje}}</div><div class="error" *ngIf="error">{{error}}</div>
<section class="panel" *ngIf="mostrarForm"><h2>{{editando?'Editar producto':'Nuevo producto'}}</h2><form [formGroup]="form" (ngSubmit)="guardar()" class="form-grid">
<label>Nombre *<input formControlName="nombre" maxlength="120"></label><label>Precio (USD) *<input type="number" min="0" step="0.01" formControlName="precio"></label>
<label>Stock *<input type="number" min="0" step="1" formControlName="stock"></label><label>Descripción<input formControlName="descripcion" maxlength="500"></label>
<div class="actions"><button [disabled]="form.invalid || guardando">{{guardando?'Guardando...':'Guardar'}}</button><button type="button" class="secondary" (click)="cancelar()">Cancelar</button></div></form></section>
<section class="panel"><div class="table-head"><h2>Listado de productos</h2><button class="secondary" (click)="cargar()">Actualizar</button></div><p *ngIf="cargando">Cargando registros...</p><div class="table-wrap"><table><thead><tr><th>ID</th><th>Nombre</th><th>Descripción</th><th>Precio</th><th>Stock</th><th>Acciones</th></tr></thead><tbody><tr *ngFor="let p of productos"><td>{{p.id}}</td><td>{{p.nombre}}</td><td>{{p.descripcion || '—'}}</td><td>{{p.precio | currency:'USD'}}</td><td>{{p.stock}}</td><td class="row-actions"><button class="small secondary" (click)="editar(p)">Editar</button><button class="small danger" (click)="borrar(p)">Eliminar</button></td></tr><tr *ngIf="!cargando && productos.length===0"><td colspan="6" class="empty">No hay productos registrados.</td></tr></tbody></table></div></section></main>`})
export class ProductosComponent implements OnInit {
 private api=inject(ProductoService); private fb=inject(FormBuilder); private auth=inject(AuthService); private router=inject(Router);
 productos:Producto[]=[]; mostrarForm=false; editando=false; idActual=0; cargando=false; guardando=false; mensaje=''; error='';
 form=this.fb.nonNullable.group({nombre:['',[Validators.required,Validators.minLength(2),Validators.maxLength(120)]],descripcion:['',[Validators.maxLength(500)]],precio:[0,[Validators.required,Validators.min(0)]],stock:[0,[Validators.required,Validators.min(0)]]});
 ngOnInit(){this.cargar();}
 cargar(){this.cargando=true;this.error='';this.api.listar().subscribe({next:d=>this.productos=d,error:e=>{this.error=e.status===401?'La sesión expiró. Inicie sesión nuevamente.':'Error al consultar productos.';this.cargando=false;},complete:()=>this.cargando=false});}
 nuevo(){this.editando=false;this.idActual=0;this.form.reset({nombre:'',descripcion:'',precio:0,stock:0});this.mostrarForm=true;this.mensaje='';}
 editar(p:Producto){this.editando=true;this.idActual=p.id;this.form.setValue({nombre:p.nombre,descripcion:p.descripcion||'',precio:p.precio,stock:p.stock});this.mostrarForm=true;this.mensaje='';}
 cancelar(){this.mostrarForm=false;}
 guardar(){if(this.form.invalid)return;this.guardando=true;this.error='';const data=this.form.getRawValue() as ProductoEntrada;const req=this.editando?this.api.actualizar(this.idActual,data):this.api.crear(data);req.subscribe({next:()=>{this.mensaje=this.editando?'Producto actualizado correctamente.':'Producto creado correctamente.';this.mostrarForm=false;this.cargar();},error:e=>{this.error=e.status===400?'Revise los datos ingresados.':'No se pudo guardar el producto.';this.guardando=false;},complete:()=>this.guardando=false});}
 borrar(p:Producto){if(!confirm(`¿Eliminar el producto "${p.nombre}"?`))return;this.api.eliminar(p.id).subscribe({next:()=>{this.mensaje='Producto eliminado.';this.cargar();},error:()=>this.error='No se pudo eliminar el producto.'});}
 salir(){this.auth.csrf().subscribe({next:()=>this.auth.logout().subscribe({next:()=>this.router.navigate(['/login']),error:()=>this.router.navigate(['/login'])}),error:()=>this.router.navigate(['/login'])});}
}
