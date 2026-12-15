import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { StockBrandsAddPage } from './stock-brands-add-page';

describe('StockBrandsAddPage', () => {
  let component: StockBrandsAddPage;
  let fixture: ComponentFixture<StockBrandsAddPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockBrandsAddPage],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(StockBrandsAddPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
