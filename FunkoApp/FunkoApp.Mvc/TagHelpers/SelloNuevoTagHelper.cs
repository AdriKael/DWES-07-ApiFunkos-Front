using Microsoft.AspNetCore.Razor.TagHelpers;

namespace FunkoApp.Mvc.TagHelpers;

/// <summary>
/// Tag Helper propio: pinta el sello de "nuevo" de un funko con EsNovedad.
/// Es el mismo Tag Helper que en la visión Razor Pages: las dos visiones comparten
/// la regla, cada una en su proyecto.
/// La regla del nombre decide el tag: a la clase se le quita el sufijo "TagHelper"
/// y el resto, en minúsculas y con guiones, es el elemento que la vista escribe.
/// SelloNuevoTagHelper → <c><sello-nuevo></c>.
/// Se registra una sola vez en Views/_ViewImports.cshtml con @addTagHelper *, FunkoApp.Mvc.
/// </summary>
[HtmlTargetElement("sello-nuevo", Attributes = "es-novedad")]
public class SelloNuevoTagHelper : TagHelper
{
    /// <summary>Si el funko es novedad y debe llevar el sello.</summary>
<<<<<<< HEAD
    public bool EsNovedad { get; set; }
=======
    public bool EsNovedad
    {
        get; set;
    }
>>>>>>> dev

    /// <inheritdoc />
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "span";

        // Trampa clásica: si la vista escribe <sello-nuevo ... />, el output llega con
        // TagMode.SelfClosing y el contenido que asignemos se descarta al escribir el HTML,
        // saliendo <span class="product-tag" />. Forzando la etiqueta de cierre se pinta el sello.
        output.TagMode = TagMode.StartTagAndEndTag;

        // Un funko que no es novedad no lleva sello: la etiqueta no se pinta en absoluto.
        if (!EsNovedad)
        {
            output.SuppressOutput();
            return;
        }

        output.Attributes.SetAttribute("class", "product-tag product-tag--nuevo");
        output.Content.SetContent("NUEVO");
    }
}
