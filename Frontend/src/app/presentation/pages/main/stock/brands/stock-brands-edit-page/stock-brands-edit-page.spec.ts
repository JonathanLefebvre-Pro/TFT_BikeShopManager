import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { StockBrandsEditPage } from './stock-brands-edit-page';

describe('StockBrandsEditPage', () => {
  let component: StockBrandsEditPage;
  let fixture: ComponentFixture<StockBrandsEditPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockBrandsEditPage],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(StockBrandsEditPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
