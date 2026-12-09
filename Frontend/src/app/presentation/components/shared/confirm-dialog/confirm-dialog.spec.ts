import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ConfirmDialog } from './confirm-dialog';

describe('ConfirmDialog', () => {
  let component: ConfirmDialog;
  let fixture: ComponentFixture<ConfirmDialog>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ConfirmDialog],
    }).compileComponents();

    fixture = TestBed.createComponent(ConfirmDialog);
    fixture.componentRef.setInput('isOpen', false);
    fixture.componentRef.setInput('message', 'Are you sure ?');
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should emit onConfirmEvent when the confirm button is clicked', () => {
    let confirmed = false;
    component.onConfirmEvent.subscribe(() => (confirmed = true));
    (fixture.nativeElement.querySelector('button.confirm') as HTMLButtonElement).click();
    expect(confirmed).toBe(true);
  });

  it('should emit onCancelEvent when the cancel button is clicked', () => {
    let cancelled = false;
    component.onCancelEvent.subscribe(() => (cancelled = true));
    (fixture.nativeElement.querySelector('button.cancel') as HTMLButtonElement).click();
    expect(cancelled).toBe(true);
  });
});
