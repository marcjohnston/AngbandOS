import { Component, Input, OnInit, forwardRef } from '@angular/core';
import { PropertyMetadataAndConfiguration } from '../property-metadata-and-configuration';
import { PropertyMetadata } from '../property-metadata';
import { getEntityName as importedGetEntityName } from '../game-designer-library.module';
import { SelectOption } from '../select-option';
import { MatIconModule } from '@angular/material/icon';
import { GameDesignerTypeComponent } from '../game-designer-type/game-designer-type.component';
import { GameDesignerPropertyEntityComponent } from './game-designer-property-entity/game-designer-property-entity.component';
import { JsonPipe } from '@angular/common';
import { GameDesignerPropertyCollectionComponent } from './game-designer-property-collection/game-designer-property-collection.component';


/**
 * Represents a component that renders a single PropertyAndMetadata.
 */
@Component({
  selector: 'app-game-designer-property',
  templateUrl: './game-designer-property.component.html',
  styleUrls: ['./game-designer-property.component.scss'],
  standalone: true,
  imports: [
    JsonPipe,
    MatIconModule,
    GameDesignerTypeComponent,
    GameDesignerPropertyCollectionComponent
  ]
})
export class GameDesignerPropertyComponent {
  @Input({ required: true }) public propertyMetadataAndConfiguration!: PropertyMetadataAndConfiguration;
  @Input({ required: true }) public gameConfiguration!: Record<string, unknown>;
  @Input({ required: true }) public gamePropertyMetadata!: PropertyMetadata[];
  @Input({ required: true }) public enumMap!: Map<string, SelectOption[]>;
  public showDebug: boolean = false;

  /***
   * Returns an entity name.  If the entity doesn't have a defined property name, the property key value will be returned.
   */
  public getEntityName(entity: any) {
    return importedGetEntityName(this.propertyMetadataAndConfiguration.propertyMetadata, entity);
  }

  /**
   * Creates a new PropertyMetadataAndConfiguration object from a child property metadata.  This is used by the game-designer-type component for recursion.
   * @param propertyMetadata
   * @returns
   */
  public createChild(childPropertyMetadata: PropertyMetadata): PropertyMetadataAndConfiguration {
    if (this.propertyMetadataAndConfiguration === null || this.propertyMetadataAndConfiguration === undefined) {
      throw new Error('propertyMetadataAndConfiguration is null or undefined');
    }

    return new PropertyMetadataAndConfiguration(childPropertyMetadata, this.propertyMetadataAndConfiguration.configuration);
  }
}
