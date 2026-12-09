import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { StockArticlesEditPage } from './stock-articles-edit-page';

describe('StockArticlesEditPage', () => {
  let component: StockArticlesEditPage;
  let fixture: ComponentFixture<StockArticlesEditPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockArticlesEditPage],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(StockArticlesEditPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
