import { getEntityName as importedGetEntityName } from '../../game-designer-library.module';
import { Component, Input } from '@angular/core';
import { PropertyMetadataAndConfiguration } from '../../property-metadata-and-configuration';
import { PropertyMetadata } from '../../property-metadata';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-game-designer-property-collection',
  templateUrl: './game-designer-property-collection.component.html',
  styleUrl: './game-designer-property-collection.component.scss',
  imports: [
    MatIconModule
  ]
})
export class GameDesignerPropertyCollectionComponent {
  @Input({ required: true }) public propertyMetadataAndConfiguration!: PropertyMetadataAndConfiguration;

  /***
   * Returns an entity name.  If the entity doesn't have a defined property name, the property key value will be returned.
   */
  public getEntityName(entity: any) {
    return importedGetEntityName(this.propertyMetadataAndConfiguration!.propertyMetadata, entity);
  }

  public addEntity() {
    const newCollectionEntity: any[] = [];
    for (const associatedProperty of this.propertyMetadataAndConfiguration.propertyMetadata.associatedProperties!) {
      newCollectionEntity.push(associatedProperty.defaultValue);
    }
    this.propertyMetadataAndConfiguration?.configuration.push(newCollectionEntity);
  }

  public deleteEntity(index: number) {
    this.propertyMetadataAndConfiguration?.configuration.splice(index, 1);
  }
}
