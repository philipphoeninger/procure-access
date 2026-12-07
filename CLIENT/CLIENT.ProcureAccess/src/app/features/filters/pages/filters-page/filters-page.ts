// SPDX-FileCopyrightText: 2025-2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { Component, inject, signal, WritableSignal, ChangeDetectionStrategy } from '@angular/core';
import { AbstractControl, FormBuilder, Validators, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { MatButtonModule } from '@angular/material/button';
import { MatStepperModule } from '@angular/material/stepper';
import { CriteriaList } from '@app/features/criteria/list/criteria-list';
import { CriteriaFilter } from '@app/features/filters/models/criteriaFilter.model';
import { TranslatePipe } from '@ngx-translate/core';
import { FiltersSelection } from '@features/filters/selection/filters-selection';

/**
 * The legacy filter `/filters`: the configurator's guard opens it while no catalog release is
 * active (O-S4-3). Step 1 chooses criteria filters, step 2 lists their criteria. Until S8-25 it was
 * `products-container` with product actions in step 2 („Produkte anzeigen“ to the legacy list and
 * three placeholder actions); they went with the legacy directory (S8-25, owner decision 1 (a)).
 * The page goes with the legacy filter in S8-31.
 */
@Component({
  selector: 'pa-filters-page',
  imports: [
    FormsModule,
    MatButtonModule,
    MatStepperModule,
    ReactiveFormsModule,
    CriteriaList,
    TranslatePipe,
    FiltersSelection
  ],
  templateUrl: './filters-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
  styleUrl: './filters-page.scss'
})
export class FiltersPage {
  protected store = inject(ProcureAccessStore);

  private _formBuilder = inject(FormBuilder);

  selectedCriteriaFiltersFormGroup = this._formBuilder.group<{ criteriaFilter: CriteriaFilter[]}>({
    criteriaFilter: []
  });
  secondFormGroup = this._formBuilder.group({
    secondCtrl: ['', (control: AbstractControl) => Validators.required(control)],
  });

    markedCriteriaFilters: WritableSignal<CriteriaFilter[]> = signal([]);

    enterFilters() {
      this.store.setSelectedCriteriaFilters(this.markedCriteriaFilters());
      // The error interceptor reports a failed request (S3-02 R1, S6-24); the list stays as it was.
      this.store.getCriteriaBySelectedCriteriaFilterIds(this.store.selectedCriteriaFiltersIds())
        .catch(() => undefined);
    }
}
