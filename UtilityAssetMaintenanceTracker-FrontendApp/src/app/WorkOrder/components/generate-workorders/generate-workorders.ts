import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-generate-workorders',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './generate-workorders.html',
  styleUrl: './generate-workorders.css'
})
export class GenerateWorkorders {
  @Input() assets: Array<any> = [];
  @Input() chosenAssetID: number | null = null;
  @Output() chosenAssetIDChange = new EventEmitter<number | null>();
  
  @Output() close = new EventEmitter<void>();
  @Output() generate = new EventEmitter<void>();

  // 🌟 UPDATED: Browser ke event stream se clear dynamic primitive number nikalna
  onAssetSelect(event: any) {
    const value = event?.target?.value;
    if (value && value !== 'null') {
      // String to Number strict parsing
      this.chosenAssetID = Number(value.split(': ')[1] || value);
    } else {
      this.chosenAssetID = null;
    }
    this.chosenAssetIDChange.emit(this.chosenAssetID); 
  }

  closePopup() {
    this.close.emit();
  }

  keepPopupOpen(event: Event) {
    event.stopPropagation();
  }

  submitGeneration() {
    if (this.chosenAssetID !== null && this.chosenAssetID !== undefined) {
      // 🌟 Dono channels ko sequence mein clear trace hit denge
      this.chosenAssetIDChange.emit(this.chosenAssetID);
      this.generate.emit(); 
    } else {
      alert("Please select an Asset ID first.");
    }
  }
}


