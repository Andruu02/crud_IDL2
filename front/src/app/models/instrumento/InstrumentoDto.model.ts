export class InstrumentoDto {
    id: number = 0;
    idTipo: number = 0;
    nombre: string = '';
    modelo: string | null = null;
    material: string | null = null;
    marca: string | null = null;
    precio: number | null = null;
    userCreate: number = 0;
    userUpdate: number | null = null;
    dateCreated: string | null = null;
    dateUpdate: string | null = null;
}