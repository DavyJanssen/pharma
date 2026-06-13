import { Routes } from '@angular/router';
import { ProductsComponent } from './pages/products/products.component';
import { BatchesComponent } from './pages/batches/batches.component';
import { StockItemsComponent } from './pages/stock-items/stock-items.component';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'products' },
  { path: 'products', component: ProductsComponent },
  { path: 'batches', component: BatchesComponent },
  { path: 'stock-items', component: StockItemsComponent }
];
