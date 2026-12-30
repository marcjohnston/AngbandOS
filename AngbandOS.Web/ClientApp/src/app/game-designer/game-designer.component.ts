import { ChangeDetectorRef, Component, NgZone, OnInit } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { MatSnackBar } from '@angular/material/snack-bar';
import { ErrorMessages } from '../modules/error-messages/error-messages.module';
import { PropertyMetadata } from './property-metadata';
import { TreeNode } from './tree-node';
import { PropertyMetadataAndConfiguration } from './property-metadata-and-configuration';
import { JsonPropertyMetadata } from './json-property-metadata';
import { getEntityName as importedGetEntityName} from './game-designer-library.module';
import { SelectOption } from './select-option';
import { GameDesignerPropertyComponent } from './game-designer-property/game-designer-property.component';
import { FooterComponent } from '../footer/footer.component';
import { NavMenuComponent } from '../nav-menu/nav-menu.component';
import { JsonGameMetadata } from './JsonGameMetadata';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';

@Component({
  selector: 'app-game-designer',
  templateUrl: './game-designer.component.html',
  styleUrls: ['./game-designer.component.scss'],
  standalone: true,
  imports: [
    GameDesignerPropertyComponent,
    FooterComponent,
    NavMenuComponent,
    MatIconModule,
    MatButtonModule
  ]
})

export class GameDesignerComponent implements OnInit {
  /**
   * A map of enum names to the list of select options for each enum value.  This is used to populate the select options for enum properties.
   */
  public enumMap = new Map<string, SelectOption[]>();

  /**
   * The unverified metadata that has been received from the game controller.  Once the metadata has been verified, it will be discarded and the tree nodes will be built.
   */
  private jsonGameMetadata: JsonGameMetadata | undefined = undefined;

  /**
   * The entire game configuration object.
   */
  public gameConfiguration: Record<string, unknown> | undefined = undefined;

  /**
   * Returns the unmodified original configuration to detect changes.
   */
  public unmodifiedConfigurationAsJson: string | undefined = undefined;

  /**
   * The root tree nodes that are being rendered in the left panel.
   */
  public rootTreeNodes: TreeNode[] | undefined = undefined;

  /**
   * The property metadata and the configuration to be rendered on demand when the user clicks a tree node; null, if the user hasn't selected any tree node.
   * It is an array because the tree node may have multiple propertyMetadataAndConfiguration objects associated with it.
   */
  public selectedPropertyMetadataAndConfigurations: PropertyMetadataAndConfiguration[] | null = null;

  /**
   * Represents the validated property metadata converted from Json mapped by the property name.  This is needed for foreign key lookups.
   */
  public gamePropertyMetadata: PropertyMetadata[] = [];

  constructor(
    private _httpClient: HttpClient,
    private _ngZone: NgZone,
    private _snackBar: MatSnackBar,
    private _changeDetectorRef: ChangeDetectorRef
  ) { }

  validateJsonPropertyMetadata(parentName: string, jsonPropertyMetadata: JsonPropertyMetadata): PropertyMetadata | undefined {
    // Check that none of the properties are undefined.
    if (jsonPropertyMetadata.propertyName === undefined) {
      this._snackBar.open(`Metadata property name is invalid after json deserialization.`, "", {
        duration: 5000
      });
      return undefined;
    }
    if (jsonPropertyMetadata.type === undefined) {
      this._snackBar.open(`Metadata property ${parentName}.${jsonPropertyMetadata.propertyName} has an invalid type value after json deserialization.`, "", {
        duration: 5000
      });
      return undefined;
    }
    if (jsonPropertyMetadata.title === undefined) {
      this._snackBar.open(`Metadata property ${parentName}.${jsonPropertyMetadata.propertyName} has an invalid title value after json deserialization.`, "", {
        duration: 5000
      });
      return undefined;
    }
    if (jsonPropertyMetadata.categoryTitle === undefined) {
      this._snackBar.open(`Metadata property ${parentName}.${jsonPropertyMetadata.propertyName} has an invalid category title value after json deserialization.`, "", {
        duration: 5000
      });
      return undefined;
    }
    if (jsonPropertyMetadata.labelIfNullable === undefined) {
      this._snackBar.open(`Metadata property ${parentName}.${jsonPropertyMetadata.propertyName} has an invalid labelIfNullable value after json deserialization.`, "", {
        duration: 5000
      });
      return undefined;
    }
    if (jsonPropertyMetadata.description === undefined) {
      this._snackBar.open(`Metadata property ${parentName}.${jsonPropertyMetadata.propertyName} has an invalid description value after json deserialization.`, "", {
        duration: 5000
      });
      return undefined;
    }
    if (jsonPropertyMetadata.defaultValue === undefined) {
      this._snackBar.open(`Metadata property ${parentName}.${jsonPropertyMetadata.propertyName} has an invalid defaultValue value after json deserialization.`, "", {
        duration: 5000
      });
      return undefined;
    }
    if (jsonPropertyMetadata.associatedProperties === undefined) {
      this._snackBar.open(`Metadata property ${parentName}.${jsonPropertyMetadata.propertyName} has an invalid associatedProperties value after json deserialization.`, "", {
        duration: 5000
      });
      return undefined;
    }
    if (jsonPropertyMetadata.entityKeyPropertyName === undefined) {
      this._snackBar.open(`Metadata property ${parentName}.${jsonPropertyMetadata.propertyName} has an invalid entityKeyPropertyName value after json deserialization.`, "", {
        duration: 5000
      });
      return undefined;
    }
    if (jsonPropertyMetadata.entityNamePropertyName === undefined) {
      this._snackBar.open(`Metadata property ${parentName}.${jsonPropertyMetadata.propertyName} has an invalid entityNamePropertyName value after json deserialization.`, "", {
        duration: 5000
      });
      return undefined;
    }
    if (jsonPropertyMetadata.entityNounTitle === undefined) {
      this._snackBar.open(`Metadata property ${parentName}.${jsonPropertyMetadata.propertyName} has an invalid entityNounTitle value after json deserialization.`, "", {
        duration: 5000
      });
      return undefined;
    }
    if (jsonPropertyMetadata.foreignCollectionName === undefined) {
      this._snackBar.open(`Metadata property ${parentName}.${jsonPropertyMetadata.propertyName} has an invalid foreignCollectionName value after json deserialization.`, "", {
        duration: 5000
      });
      return undefined;
    }

    // Now check for data types that require additional properties to not be null.
    // Validate that entityKeyPropertyName is not null.
    switch (jsonPropertyMetadata.type) {
      case "collection":
        if (jsonPropertyMetadata.entityKeyPropertyName === null) {
          this._snackBar.open(`Collection metadata property ${parentName}.${jsonPropertyMetadata.propertyName} has an null entityKeyPropertyName value.`, "", {
            duration: 5000
          });
          return undefined;
        }
        break;
    }

    // Validate that foreignCollectionName is not null.
    switch (jsonPropertyMetadata.type) {
      case "foreign-key":
      case "enum":
        if (jsonPropertyMetadata.foreignCollectionName === null) {
          this._snackBar.open(`Collection metadata property ${parentName}.${jsonPropertyMetadata.propertyName} has an null foreignCollectionName value.`, "", {
            duration: 5000
          });
          return undefined;
        }
        break;
    }

    // Validate that associated properties is not null.
    let collectionPropertyMetadataList: PropertyMetadata[] | null = null;
    switch (jsonPropertyMetadata.type) {
      case "collection":
      case "tuple":
      case "tuples":
      case "tuples?":
      case "array":
        if (jsonPropertyMetadata.associatedProperties !== null) {
          collectionPropertyMetadataList = [];
          for (let jsonCollectionPropertyMetadata of jsonPropertyMetadata.associatedProperties) {
            const childParentName: string = `${parentName}.${jsonCollectionPropertyMetadata.propertyName}`;
            const collectionPropertyMetadata: PropertyMetadata | undefined = this.validateJsonPropertyMetadata(childParentName, jsonCollectionPropertyMetadata);
            if (collectionPropertyMetadata === undefined) {
              this._snackBar.open(`Collection metadata property ${parentName}.${jsonPropertyMetadata.propertyName} has an null propertyMetadatas element value.`, "", {
                duration: 5000
              });
              return undefined;
            }

            collectionPropertyMetadataList.push(collectionPropertyMetadata);
          }
        }
        break;
    }

    return new PropertyMetadata(jsonPropertyMetadata.type,
      jsonPropertyMetadata.propertyName,
      jsonPropertyMetadata.title,
      jsonPropertyMetadata.categoryTitle,
      jsonPropertyMetadata.labelIfNullable,
      jsonPropertyMetadata.description,
      jsonPropertyMetadata.defaultValue,
      collectionPropertyMetadataList,
      jsonPropertyMetadata.entityKeyPropertyName,
      jsonPropertyMetadata.entityNamePropertyName,
      jsonPropertyMetadata.entityNounTitle,
      jsonPropertyMetadata.foreignCollectionName);
  }

  /**
   * Checks for the asychronous arrival of both the metadata and the configuration data.  When both have been received, it parses the metadata JSON object to ensure the metadata
   * is valid and builds the tree view with the metadata and the configuration details for every node.  
   * @returns
   */
  initialize() {
    // Wait until the metadata and the configuration have been loaded before we can build the tree nodes.
    if (this.jsonGameMetadata !== undefined && this.gameConfiguration !== undefined) {
      const rootTreeNodes: TreeNode[] = [];
      const gameSettingsPropertyAndMetadataAndConfigurations: PropertyMetadataAndConfiguration[] = []; // We will need to build the game settings tree node manually.

      // Validate that the metadata enums property is not undefined.
      if (this.jsonGameMetadata.enums === undefined) {
        this._snackBar.open(`The 'enums' game metadata is undefined.`, "", {
          duration: 5000
        });
        return;
      }

      // Validate that the metadata properties property is not undefined.
      if (this.jsonGameMetadata.properties === undefined) {
        this._snackBar.open(`The 'properties' game metadata is undefined.`, "", {
          duration: 5000
        });
        return;
      }

      // Store enum options by enum name in the enumMap.
      for (const jsonEnumMetadata of this.jsonGameMetadata.enums) {
        if (jsonEnumMetadata.name === undefined) {
          this._snackBar.open(`Metadata enum name is invalid after json deserialization.`, "", {
            duration: 5000
          });
          return;
        }

        if (jsonEnumMetadata.options === undefined) {
          this._snackBar.open(`Metadata enum ${jsonEnumMetadata.name} options are invalid after json deserialization.`, "", {
            duration: 5000
          });
          return;
        }

        // Build the select options.
        const selectOptions: SelectOption[] = [];
        for (const jsonEnumOption of jsonEnumMetadata.options) {
          if (jsonEnumOption.name === undefined || jsonEnumOption.value === undefined) {
            this._snackBar.open(`Metadata enum ${jsonEnumMetadata.name} contains an invalid enum option after json deserialization.`, "", {
              duration: 5000
            });
            return;
          }

          selectOptions.push(new SelectOption(jsonEnumOption.name, jsonEnumOption.value.toString()));
        }

        // Ensure we did not send a duplicate.
        if (this.enumMap.has(jsonEnumMetadata.name)) {
          this._snackBar.open(`Metadata enum ${jsonEnumMetadata.name} is duplicate.`, "", {
            duration: 5000
          });
          return;
        }

        // Preserve the enum map.
        this.enumMap.set(jsonEnumMetadata.name, selectOptions);
      }

      // Now build the tree structure.
      for (var jsonPropertyMetadata of this.jsonGameMetadata.properties) {
        // We need to validate the json metadata before we can provide it to a tree node.
        const propertyMetadata = this.validateJsonPropertyMetadata("GameConfiguration", jsonPropertyMetadata);
        if (propertyMetadata === undefined) {
          throw new Error(`Metadata property ${jsonPropertyMetadata.propertyName} is invalid after json deserialization.`);
        }

        // Append the validated property metadata to the validated property metadata array.
        this.gamePropertyMetadata.push(propertyMetadata);

        switch (propertyMetadata.type) {
          case "collection":
            // Get all of the entities for this collection from the current configuration. They will become child tree nodes.
            const entityTable: unknown = this.gameConfiguration[propertyMetadata.propertyName];

            // Ensure the configuration matched the metadata and it must be an array.
            if (!Array.isArray(entityTable)) {
              this._snackBar.open(`The ${propertyMetadata.propertyName} collection does not exist in the configuration.`, "", {
                duration: 5000
              });
              return;
            }

            if (!(Symbol.iterator in Object(entityTable))) {
              this._snackBar.open(`The ${propertyMetadata.propertyName} collection does not exist in the configuration.`, "", {
                duration: 5000
              });
              return;
            }

            // Build the child tree nodes that will be attached to this parent node.
            const childTreeNodes: TreeNode[] = [];

            // While we build the child nodes, each item in this "physical" collection becomes a select option in the foreign key collection.
            const selectOptions: SelectOption[] = [];

            // Enumerate the entities in this "physical" collection.
            for (var entity of entityTable) {
              // Get the key value for the entity.
              const keyValue = entity[propertyMetadata.entityKeyPropertyName!]; // collectionKeyPropertyName was already validated.

              // Now generate the entity name for the tree node title.
              const entityName = importedGetEntityName(propertyMetadata, entity);

              // Build the child tree node for each entity of the collection.
              const childPropertyMetadataAndConfiguration = new PropertyMetadataAndConfiguration(propertyMetadata, entity);
              childTreeNodes.push(new TreeNode(entityName, null, [childPropertyMetadataAndConfiguration]));

              // Add the key value to the collection keys array.  This array will be assigned to the collections Map that is used for foreign key references.
              selectOptions.push(new SelectOption(entityName, keyValue));
            }

            // This is the parent node, we are not rendering any children.
            const collectionPropertyMetadataAndConfiguration = new PropertyMetadataAndConfiguration(propertyMetadata, entityTable); // This is the parent node with no children (null).
            const collectionTreeNode = new TreeNode(propertyMetadata.title!, childTreeNodes, [collectionPropertyMetadataAndConfiguration]);
            rootTreeNodes.push(collectionTreeNode);
            break;
          case "strings":
            const stringArrayPropertyMetadataAndConfiguration = new PropertyMetadataAndConfiguration(propertyMetadata, this.gameConfiguration);
              const stringArrayTreeNode = new TreeNode(propertyMetadata.renderTitle, null, [stringArrayPropertyMetadataAndConfiguration]);
              rootTreeNodes.push(stringArrayTreeNode);
            break;
          default:
            const gameSettingPropertyAndMetadataConfiguration = new PropertyMetadataAndConfiguration(propertyMetadata, this.gameConfiguration);
            gameSettingsPropertyAndMetadataAndConfigurations.push(gameSettingPropertyAndMetadataConfiguration);
            break;
        }
      }

      // We can throw away the jsonGameMetadata now that we have built the tree nodes and the collection map.
      this.jsonGameMetadata = undefined;

      // Sort the root tree nodes by title.
      rootTreeNodes.sort((treeNodeA, treeNodeB) => treeNodeA.title.localeCompare(treeNodeB.title));

      // Build the Game Settings tree node to place at the top of the tree.
      const gameSettingsTreeNode = new TreeNode("Game Settings", null, gameSettingsPropertyAndMetadataAndConfigurations);

      // Assign the list to comply with the Angular change detection assignment.
      this.rootTreeNodes = [gameSettingsTreeNode, ...rootTreeNodes];

      // Angular apparently isn't detecting the change for rootTreeNodes.  Manually schedule it now.
      this._changeDetectorRef.detectChanges();
    }
  }

  public get isModified(): boolean {
    return JSON.stringify(this.gameConfiguration) != this.unmodifiedConfigurationAsJson;
  }

  //save the new configuration 
  public save(promptMessage: string = "Name configuration:"): void {
    //ask user to name the configuration
    const configName: string | null = prompt(promptMessage);
    if (configName) {
      this._httpClient.post(`/apiv1/configurations/${encodeURIComponent(configName)}`, this.gameConfiguration).toPromise().then(() => {
        // success
        this._ngZone.run(() => {
          this._snackBar.open("Saved", "", { duration: 3000 });
          this.unmodifiedConfigurationAsJson = JSON.stringify(this.gameConfiguration);
        });
      }, (_errorResponse: HttpErrorResponse) => {
        //if the error is 409 (name already exists) re-ask for a name
        if (_errorResponse.status === 409) {
          const reason = ErrorMessages.getMessage(_errorResponse).join(' ');
          this.save(`${reason} Choose another name:`);
        } else {
          this._snackBar.open(ErrorMessages.getMessage(_errorResponse).join('\n'), "", { duration: 5000 });
        }
      });
    }
  }

  public treeNodeClicked(treeNode: TreeNode) {
    // Activate the tree node property metadata and configuration.
    this.selectedPropertyMetadataAndConfigurations = treeNode.propertyMetadataAndConfigurations;
  }

  ngOnInit(): void {
    this._httpClient.get<JsonGameMetadata>(`/apiv1/configurations/metadata`).toPromise().then((_jsonGameMetadata) => {
      this._ngZone.run(() => {
        if (_jsonGameMetadata !== undefined) {
          this.jsonGameMetadata = _jsonGameMetadata;
          this.initialize();
        }
      });
    }, (_errorResponse: HttpErrorResponse) => {
      this._snackBar.open(ErrorMessages.getMessage(_errorResponse).join('\n'), "", {
        duration: 5000
      });
    });

    this._httpClient.get<any>(`/apiv1/configurations/default`).toPromise().then((_configuration) => {
      this._ngZone.run(() => {
        if (_configuration !== undefined) {
          // Keep a reference to the configuration.
          this.gameConfiguration = _configuration;

          // Make a deep-copy of the configuration to detect changes.
          this.unmodifiedConfigurationAsJson = JSON.stringify(_configuration);
          this.initialize();
        }
      });
    }, (_errorResponse: HttpErrorResponse) => {
      this._snackBar.open(ErrorMessages.getMessage(_errorResponse).join('\n'), "", {
        duration: 5000
      });
    });
  }
}

