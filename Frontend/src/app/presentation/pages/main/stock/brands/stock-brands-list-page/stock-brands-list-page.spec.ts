import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { StockBrandsListPage } from './stock-brands-list-page';

describe('StockBrandsListPage', () => {
  let component: StockBrandsListPage;
  let fixture: ComponentFixture<StockBrandsListPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockBrandsListPage],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(StockBrandsListPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
