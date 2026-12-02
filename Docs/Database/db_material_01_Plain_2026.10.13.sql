--
-- PostgreSQL database dump
--

-- Dumped from database version 17.2
-- Dumped by pg_dump version 17.2

-- Started on 2026-10-13 11:56:32

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- TOC entry 256 (class 1255 OID 16389)
-- Name: function_sync_cable_to_registry(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.function_sync_cable_to_registry() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
BEGIN
INSERT INTO materials_registry (material_type, unit)
VALUES (NEW.material_type, NEW.id_unit)
RETURNING id INTO NEW.id_registry;
RETURN NEW;
END;
$$;


ALTER FUNCTION public.function_sync_cable_to_registry() OWNER TO postgres;

--
-- TOC entry 257 (class 1255 OID 16390)
-- Name: function_sync_conduit_to_registry(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.function_sync_conduit_to_registry() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
BEGIN
    INSERT INTO materials_registry (material_type, unit)
    VALUES (NEW.material_type, NEW.id_unit)
    RETURNING id INTO NEW.id_registry; 
    
    RETURN NEW;
END;
$$;


ALTER FUNCTION public.function_sync_conduit_to_registry() OWNER TO postgres;

--
-- TOC entry 258 (class 1255 OID 16391)
-- Name: function_sync_fastener_to_registry(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.function_sync_fastener_to_registry() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
BEGIN
INSERT INTO materials_registry (material_type, unit)
VALUES (NEW.material_type, NEW.id_unit)
RETURNING id INTO NEW.id_registry;
RETURN NEW;
END;
$$;


ALTER FUNCTION public.function_sync_fastener_to_registry() OWNER TO postgres;

--
-- TOC entry 259 (class 1255 OID 16392)
-- Name: generate_cable_name(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.generate_cable_name() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
DECLARE
	v_cable_type VARCHAR;
	v_pair_count INTEGER;
	v_core_count INTEGER;
	v_cross_section NUMERIC;
	v_cable_properties VARCHAR;
BEGIN
	IF NEW.name_material IS NOT NULL THEN
		RETURN NEW;
	END IF;

	SELECT cable_type INTO v_cable_type
	FROM cable_types
	WHERE id = NEW.cable_type_id;

	SELECT pair_count, core_count, cross_section 
	INTO v_pair_count, v_core_count, v_cross_section
	FROM cable_properties
	WHERE id = NEW.cable_properties_id;

	IF v_pair_count = 0 THEN
		v_cable_properties := v_core_count || 'x' || v_cross_section;
	ELSIF v_pair_count > 0 THEN
		v_cable_properties := v_pair_count || 'x' || v_core_count || 'x' || v_cross_section;
	ELSE
		v_cable_properties := '???';
	END IF;

	NEW.name_material := 'Кабель ' || COALESCE(v_cable_type, '???') || ' ' || v_cable_properties;

	RETURN NEW;
END;
$$;


ALTER FUNCTION public.generate_cable_name() OWNER TO postgres;

--
-- TOC entry 260 (class 1255 OID 16393)
-- Name: generate_conduit_name(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.generate_conduit_name() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
DECLARE
	v_conduit_type VARCHAR;
	v_conduit_size INTEGER;
BEGIN

	IF NEW.name_material IS NOT NULL THEN
		RETURN NEW;
	END IF;

	SELECT conduit_type INTO v_conduit_type
	FROM conduit_types
	WHERE id = NEW.conduit_type_id;

	SELECT conduit_size INTO v_conduit_size
	FROM conduit_sizes
	WHERE id = NEW.conduit_size_id;	
	
	NEW.name_material := 'Металлорукав ' 
	|| COALESCE(v_conduit_type, '???') || ' ' 
	|| COALESCE(v_conduit_size::TEXT, '???');		
		
	RETURN NEW;
END;
$$;


ALTER FUNCTION public.generate_conduit_name() OWNER TO postgres;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- TOC entry 217 (class 1259 OID 16394)
-- Name: cable_catalog; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.cable_catalog (
    id integer NOT NULL,
    manufacturer_id integer NOT NULL,
    cable_type_id integer NOT NULL,
    cable_properties_id integer NOT NULL,
    outer_diameter_mm numeric(5,2) NOT NULL,
    sku character varying(64),
    id_unit integer DEFAULT 4 NOT NULL,
    id_registry integer NOT NULL,
    material_type character varying(64) DEFAULT 'cable'::character varying NOT NULL,
    name_material character varying(256),
    CONSTRAINT cable_catalog_material_type_check CHECK (((material_type)::text = 'cable'::text)),
    CONSTRAINT cable_catalog_outer_diameter_mm_check CHECK ((outer_diameter_mm > (0)::numeric))
);


ALTER TABLE public.cable_catalog OWNER TO postgres;

--
-- TOC entry 218 (class 1259 OID 16401)
-- Name: cable_catalog_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.cable_catalog_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.cable_catalog_id_seq OWNER TO postgres;

--
-- TOC entry 5102 (class 0 OID 0)
-- Dependencies: 218
-- Name: cable_catalog_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.cable_catalog_id_seq OWNED BY public.cable_catalog.id;


--
-- TOC entry 219 (class 1259 OID 16402)
-- Name: cable_list; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.cable_list (
    id integer NOT NULL,
    id_project integer,
    cable_tag character varying(16) NOT NULL,
    cable_length integer,
    start_route character varying(264),
    end_route character varying(264),
    cable_reserve_k numeric(4,2) DEFAULT 0.0,
    id_available_material integer,
    id_project_material_cable integer
);


ALTER TABLE public.cable_list OWNER TO postgres;

--
-- TOC entry 220 (class 1259 OID 16408)
-- Name: cable_list_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.cable_list_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.cable_list_id_seq OWNER TO postgres;

--
-- TOC entry 5103 (class 0 OID 0)
-- Dependencies: 220
-- Name: cable_list_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.cable_list_id_seq OWNED BY public.cable_list.id;


--
-- TOC entry 221 (class 1259 OID 16409)
-- Name: cable_properties; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.cable_properties (
    id integer NOT NULL,
    pair_count integer DEFAULT 0,
    core_count integer NOT NULL,
    cross_section numeric(6,2) NOT NULL,
    CONSTRAINT cable_properties_core_count_check CHECK ((core_count > 0)),
    CONSTRAINT cable_properties_cross_section_check CHECK ((cross_section > (0)::numeric)),
    CONSTRAINT cable_properties_pair_count_check CHECK ((pair_count >= 0))
);


ALTER TABLE public.cable_properties OWNER TO postgres;

--
-- TOC entry 222 (class 1259 OID 16416)
-- Name: cable_properties_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.cable_properties_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.cable_properties_id_seq OWNER TO postgres;

--
-- TOC entry 5104 (class 0 OID 0)
-- Dependencies: 222
-- Name: cable_properties_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.cable_properties_id_seq OWNED BY public.cable_properties.id;


--
-- TOC entry 223 (class 1259 OID 16417)
-- Name: cable_segment_list; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.cable_segment_list (
    id integer NOT NULL,
    cable_tag_id integer,
    segment_length numeric(8,2),
    laying_method character varying(64),
    index_number integer,
    revit_id character varying(128),
    segment_level character varying(64),
    revit_segment_tag integer,
    segment_reserve_k numeric(4,2) DEFAULT 0.0,
    route_material_id integer,
    fasteners_route_id integer,
    project_available_route_material_id integer,
    project_available_fasteners_route_id integer
);


ALTER TABLE public.cable_segment_list OWNER TO postgres;

--
-- TOC entry 224 (class 1259 OID 16421)
-- Name: cable_segment_list_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.cable_segment_list_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.cable_segment_list_id_seq OWNER TO postgres;

--
-- TOC entry 5105 (class 0 OID 0)
-- Dependencies: 224
-- Name: cable_segment_list_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.cable_segment_list_id_seq OWNED BY public.cable_segment_list.id;


--
-- TOC entry 225 (class 1259 OID 16422)
-- Name: cable_types; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.cable_types (
    id integer NOT NULL,
    cable_type character varying(64) NOT NULL
);


ALTER TABLE public.cable_types OWNER TO postgres;

--
-- TOC entry 226 (class 1259 OID 16425)
-- Name: conduit_catalog; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.conduit_catalog (
    id integer NOT NULL,
    manufacturer_id integer NOT NULL,
    conduit_type_id integer NOT NULL,
    conduit_size_id integer NOT NULL,
    outer_diameter_mm numeric(5,2) NOT NULL,
    inner_diameter_mm numeric(5,2) NOT NULL,
    sku character varying(64),
    id_unit integer DEFAULT 4 NOT NULL,
    id_registry integer NOT NULL,
    material_type character varying(64) DEFAULT 'conduit'::character varying NOT NULL,
    name_material character varying(256),
    CONSTRAINT conduit_catalog_conduit_size_id_check CHECK ((conduit_size_id > 0)),
    CONSTRAINT conduit_catalog_conduit_type_id_check CHECK ((conduit_type_id > 0)),
    CONSTRAINT conduit_catalog_inner_diameter_mm_check CHECK ((inner_diameter_mm > (0)::numeric)),
    CONSTRAINT conduit_catalog_manufacturer_id_check CHECK ((manufacturer_id > 0)),
    CONSTRAINT conduit_catalog_material_type_check CHECK (((material_type)::text = 'conduit'::text)),
    CONSTRAINT conduit_catalog_outer_diameter_mm_check CHECK ((outer_diameter_mm > (0)::numeric))
);


ALTER TABLE public.conduit_catalog OWNER TO postgres;

--
-- TOC entry 227 (class 1259 OID 16436)
-- Name: conduit_catalog_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.conduit_catalog_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.conduit_catalog_id_seq OWNER TO postgres;

--
-- TOC entry 5106 (class 0 OID 0)
-- Dependencies: 227
-- Name: conduit_catalog_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.conduit_catalog_id_seq OWNED BY public.conduit_catalog.id;


--
-- TOC entry 228 (class 1259 OID 16437)
-- Name: conduit_sizes; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.conduit_sizes (
    id integer NOT NULL,
    conduit_size integer NOT NULL,
    CONSTRAINT conduit_sizes_conduit_size_check CHECK ((conduit_size > 0))
);


ALTER TABLE public.conduit_sizes OWNER TO postgres;

--
-- TOC entry 229 (class 1259 OID 16441)
-- Name: conduit_sizes_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.conduit_sizes_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.conduit_sizes_id_seq OWNER TO postgres;

--
-- TOC entry 5107 (class 0 OID 0)
-- Dependencies: 229
-- Name: conduit_sizes_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.conduit_sizes_id_seq OWNED BY public.conduit_sizes.id;


--
-- TOC entry 230 (class 1259 OID 16442)
-- Name: conduit_types; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.conduit_types (
    id integer NOT NULL,
    conduit_type character varying(32) NOT NULL
);


ALTER TABLE public.conduit_types OWNER TO postgres;

--
-- TOC entry 231 (class 1259 OID 16445)
-- Name: cunduit_types_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.cunduit_types_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.cunduit_types_id_seq OWNER TO postgres;

--
-- TOC entry 5108 (class 0 OID 0)
-- Dependencies: 231
-- Name: cunduit_types_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.cunduit_types_id_seq OWNED BY public.conduit_types.id;


--
-- TOC entry 232 (class 1259 OID 16446)
-- Name: fastener_catalog; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.fastener_catalog (
    id integer NOT NULL,
    manufacturer_id integer NOT NULL,
    min_diameter numeric(6,2) NOT NULL,
    max_diameter numeric(6,2) NOT NULL,
    sku character varying(64),
    id_unit integer NOT NULL,
    id_registry integer NOT NULL,
    material_type character varying(64) NOT NULL,
    name_material character varying(256),
    package_quantity integer NOT NULL,
    CONSTRAINT check_diameter_range CHECK ((max_diameter >= min_diameter)),
    CONSTRAINT fastener_catalog_max_diameter_check CHECK ((max_diameter > (0)::numeric)),
    CONSTRAINT fastener_catalog_min_diameter_check CHECK ((min_diameter > (0)::numeric)),
    CONSTRAINT fastener_catalog_package_quantity_check CHECK ((package_quantity > 0))
);


ALTER TABLE public.fastener_catalog OWNER TO postgres;

--
-- TOC entry 233 (class 1259 OID 16453)
-- Name: fastener_catalog_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.fastener_catalog_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.fastener_catalog_id_seq OWNER TO postgres;

--
-- TOC entry 5109 (class 0 OID 0)
-- Dependencies: 233
-- Name: fastener_catalog_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.fastener_catalog_id_seq OWNED BY public.fastener_catalog.id;


--
-- TOC entry 234 (class 1259 OID 16454)
-- Name: materials_registry; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.materials_registry (
    id integer NOT NULL,
    material_type character varying(64) NOT NULL,
    unit integer NOT NULL
);


ALTER TABLE public.materials_registry OWNER TO postgres;

--
-- TOC entry 235 (class 1259 OID 16457)
-- Name: project_materials; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.project_materials (
    id integer NOT NULL,
    id_project integer,
    id_cable integer,
    id_cable_segment integer,
    id_materials_registry integer NOT NULL,
    quantity numeric(10,2) NOT NULL,
    CONSTRAINT check_material_quantity CHECK ((quantity >= (0)::numeric)),
    CONSTRAINT check_single_binding CHECK ((((((id_project IS NOT NULL))::integer + ((id_cable IS NOT NULL))::integer) + ((id_cable_segment IS NOT NULL))::integer) = 1))
);


ALTER TABLE public.project_materials OWNER TO postgres;

--
-- TOC entry 236 (class 1259 OID 16462)
-- Name: full_segment_list; Type: VIEW; Schema: public; Owner: postgres
--

CREATE VIEW public.full_segment_list AS
 SELECT csl.id,
    csl.cable_tag_id,
    csl.revit_segment_tag,
    csl.segment_level,
    csl.segment_reserve_k,
    csl.segment_length,
    con.name_material AS conduit_name,
    pm_route.quantity AS route_quantity,
    fc.name_material AS fastener_name,
    pm_fastener.quantity AS fastener_quantity,
    cl.id_project,
    cl.cable_tag,
    cl.start_route,
    cl.end_route,
    ct.cable_type,
        CASE
            WHEN (cp.pair_count IS NULL) THEN ((cp.core_count || 'x'::text) || cp.cross_section)
            ELSE ((((cp.pair_count || 'x'::text) || cp.core_count) || 'x'::text) || cp.cross_section)
        END AS cable_properties_combination,
    cl.cable_reserve_k,
    cl.cable_length,
    cc.name_material AS cable_name,
    pm_cable.quantity AS cable_quantity
   FROM ((((((((((((public.cable_segment_list csl
     LEFT JOIN public.project_materials pm_route ON ((pm_route.id = csl.route_material_id)))
     LEFT JOIN public.materials_registry mr_route ON ((pm_route.id_materials_registry = mr_route.id)))
     LEFT JOIN public.conduit_catalog con ON ((mr_route.id = con.id_registry)))
     LEFT JOIN public.project_materials pm_fastener ON ((pm_fastener.id = csl.fasteners_route_id)))
     LEFT JOIN public.materials_registry mr_fastener ON ((pm_fastener.id_materials_registry = mr_fastener.id)))
     LEFT JOIN public.fastener_catalog fc ON ((mr_fastener.id = fc.id_registry)))
     LEFT JOIN public.cable_list cl ON ((csl.cable_tag_id = cl.id)))
     LEFT JOIN public.project_materials pm_cable ON ((cl.id_project_material_cable = pm_cable.id)))
     LEFT JOIN public.materials_registry mr_cable ON ((pm_cable.id_materials_registry = mr_cable.id)))
     LEFT JOIN public.cable_catalog cc ON ((mr_cable.id = cc.id_registry)))
     LEFT JOIN public.cable_types ct ON ((cc.cable_type_id = ct.id)))
     LEFT JOIN public.cable_properties cp ON ((cc.cable_properties_id = cp.id)));


ALTER VIEW public.full_segment_list OWNER TO postgres;

--
-- TOC entry 237 (class 1259 OID 16467)
-- Name: manufacturers; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.manufacturers (
    id integer NOT NULL,
    manufacturer character varying(255) NOT NULL
);


ALTER TABLE public.manufacturers OWNER TO postgres;

--
-- TOC entry 238 (class 1259 OID 16470)
-- Name: manufacturers_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.manufacturers_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.manufacturers_id_seq OWNER TO postgres;

--
-- TOC entry 5110 (class 0 OID 0)
-- Dependencies: 238
-- Name: manufacturers_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.manufacturers_id_seq OWNED BY public.manufacturers.id;


--
-- TOC entry 239 (class 1259 OID 16471)
-- Name: material_types; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.material_types (
    code character varying(64) NOT NULL,
    type_name character varying(128) NOT NULL
);


ALTER TABLE public.material_types OWNER TO postgres;

--
-- TOC entry 240 (class 1259 OID 16474)
-- Name: materials_registry_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.materials_registry_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.materials_registry_id_seq OWNER TO postgres;

--
-- TOC entry 5111 (class 0 OID 0)
-- Dependencies: 240
-- Name: materials_registry_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.materials_registry_id_seq OWNED BY public.materials_registry.id;


--
-- TOC entry 241 (class 1259 OID 16475)
-- Name: project_available_materials; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.project_available_materials (
    id integer NOT NULL,
    id_project integer NOT NULL,
    id_materials_registry integer NOT NULL
);


ALTER TABLE public.project_available_materials OWNER TO postgres;

--
-- TOC entry 242 (class 1259 OID 16478)
-- Name: project_available_materials_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.project_available_materials_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.project_available_materials_id_seq OWNER TO postgres;

--
-- TOC entry 5112 (class 0 OID 0)
-- Dependencies: 242
-- Name: project_available_materials_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.project_available_materials_id_seq OWNED BY public.project_available_materials.id;


--
-- TOC entry 243 (class 1259 OID 16479)
-- Name: projects; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.projects (
    id integer NOT NULL,
    id_work_object integer,
    project_discipline character varying(8),
    name_project character varying(256)
);


ALTER TABLE public.projects OWNER TO postgres;

--
-- TOC entry 244 (class 1259 OID 16482)
-- Name: project_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.project_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.project_id_seq OWNER TO postgres;

--
-- TOC entry 5113 (class 0 OID 0)
-- Dependencies: 244
-- Name: project_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.project_id_seq OWNED BY public.projects.id;


--
-- TOC entry 245 (class 1259 OID 16483)
-- Name: project_materials_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.project_materials_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.project_materials_id_seq OWNER TO postgres;

--
-- TOC entry 5114 (class 0 OID 0)
-- Dependencies: 245
-- Name: project_materials_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.project_materials_id_seq OWNED BY public.project_materials.id;


--
-- TOC entry 246 (class 1259 OID 16484)
-- Name: project_settings; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.project_settings (
    id_project integer NOT NULL,
    key_parameter character varying(64) NOT NULL,
    value_parameter character varying(256)
);


ALTER TABLE public.project_settings OWNER TO postgres;

--
-- TOC entry 247 (class 1259 OID 16487)
-- Name: route_segments; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.route_segments (
    id integer NOT NULL,
    project_id integer NOT NULL,
    segment_index integer,
    segment_length numeric(7,2) NOT NULL,
    laying_method character varying(128),
    segment_level character varying(128),
    revit_guid character varying(64)
);


ALTER TABLE public.route_segments OWNER TO postgres;

--
-- TOC entry 248 (class 1259 OID 16490)
-- Name: route_segments_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.route_segments_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.route_segments_id_seq OWNER TO postgres;

--
-- TOC entry 5115 (class 0 OID 0)
-- Dependencies: 248
-- Name: route_segments_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.route_segments_id_seq OWNED BY public.route_segments.id;


--
-- TOC entry 249 (class 1259 OID 16491)
-- Name: settings_metadata; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.settings_metadata (
    key_parameter character varying(64) NOT NULL,
    name_parameter character varying(128) NOT NULL,
    description text,
    default_value character varying(64)
);


ALTER TABLE public.settings_metadata OWNER TO postgres;

--
-- TOC entry 250 (class 1259 OID 16496)
-- Name: types_of_cables_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.types_of_cables_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.types_of_cables_id_seq OWNER TO postgres;

--
-- TOC entry 5116 (class 0 OID 0)
-- Dependencies: 250
-- Name: types_of_cables_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.types_of_cables_id_seq OWNED BY public.cable_types.id;


--
-- TOC entry 251 (class 1259 OID 16497)
-- Name: units_of_measure; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.units_of_measure (
    id integer NOT NULL,
    abbreviatation character varying(10) NOT NULL,
    full_name character varying(30) NOT NULL
);


ALTER TABLE public.units_of_measure OWNER TO postgres;

--
-- TOC entry 252 (class 1259 OID 16500)
-- Name: units_of_measure_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.units_of_measure_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.units_of_measure_id_seq OWNER TO postgres;

--
-- TOC entry 5117 (class 0 OID 0)
-- Dependencies: 252
-- Name: units_of_measure_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.units_of_measure_id_seq OWNED BY public.units_of_measure.id;


--
-- TOC entry 253 (class 1259 OID 16501)
-- Name: v_project_materials_summary; Type: VIEW; Schema: public; Owner: postgres
--

CREATE VIEW public.v_project_materials_summary AS
 WITH combined_materials AS (
         SELECT cl.id_project,
            cabcat.name_material,
            cabcat.sku,
            mnf.manufacturer,
            units.abbreviatation AS abbreviation,
            pm.quantity
           FROM (((((public.project_materials pm
             JOIN public.materials_registry mr ON ((mr.id = pm.id_materials_registry)))
             JOIN public.cable_catalog cabcat ON ((cabcat.id_registry = mr.id)))
             JOIN public.cable_list cl ON ((pm.id_cable = cl.id)))
             LEFT JOIN public.manufacturers mnf ON ((cabcat.manufacturer_id = mnf.id)))
             LEFT JOIN public.units_of_measure units ON ((mr.unit = units.id)))
        UNION ALL
         SELECT cl.id_project,
            concat.name_material,
            concat.sku,
            mnf.manufacturer,
            units.abbreviatation,
            pm.quantity
           FROM ((((((public.project_materials pm
             JOIN public.materials_registry mr ON ((mr.id = pm.id_materials_registry)))
             JOIN public.conduit_catalog concat ON ((concat.id_registry = mr.id)))
             JOIN public.cable_segment_list csl ON ((csl.id = pm.id_cable_segment)))
             JOIN public.cable_list cl ON ((csl.cable_tag_id = cl.id)))
             LEFT JOIN public.manufacturers mnf ON ((concat.manufacturer_id = mnf.id)))
             LEFT JOIN public.units_of_measure units ON ((mr.unit = units.id)))
        UNION ALL
         SELECT cl.id_project,
            fastcat.name_material,
            fastcat.sku,
            mnf.manufacturer,
            units.abbreviatation,
            pm.quantity
           FROM ((((((public.project_materials pm
             JOIN public.materials_registry mr ON ((mr.id = pm.id_materials_registry)))
             JOIN public.fastener_catalog fastcat ON ((fastcat.id_registry = mr.id)))
             JOIN public.cable_segment_list csl ON ((csl.id = pm.id_cable_segment)))
             JOIN public.cable_list cl ON ((csl.cable_tag_id = cl.id)))
             LEFT JOIN public.manufacturers mnf ON ((fastcat.manufacturer_id = mnf.id)))
             LEFT JOIN public.units_of_measure units ON ((mr.unit = units.id)))
        )
 SELECT id_project,
    name_material,
    sku,
    manufacturer,
    abbreviation,
    sum(quantity) AS total_quantity
   FROM combined_materials
  GROUP BY id_project, name_material, sku, manufacturer, abbreviation
  ORDER BY id_project, name_material;


ALTER VIEW public.v_project_materials_summary OWNER TO postgres;

--
-- TOC entry 254 (class 1259 OID 16506)
-- Name: work_objects; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.work_objects (
    id integer NOT NULL,
    year_object integer,
    name_object character varying(100),
    code_object character varying(32)
);


ALTER TABLE public.work_objects OWNER TO postgres;

--
-- TOC entry 255 (class 1259 OID 16509)
-- Name: work_object_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.work_object_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.work_object_id_seq OWNER TO postgres;

--
-- TOC entry 5118 (class 0 OID 0)
-- Dependencies: 255
-- Name: work_object_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.work_object_id_seq OWNED BY public.work_objects.id;


--
-- TOC entry 4800 (class 2604 OID 16510)
-- Name: cable_catalog id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_catalog ALTER COLUMN id SET DEFAULT nextval('public.cable_catalog_id_seq'::regclass);


--
-- TOC entry 4803 (class 2604 OID 16511)
-- Name: cable_list id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_list ALTER COLUMN id SET DEFAULT nextval('public.cable_list_id_seq'::regclass);


--
-- TOC entry 4805 (class 2604 OID 16512)
-- Name: cable_properties id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_properties ALTER COLUMN id SET DEFAULT nextval('public.cable_properties_id_seq'::regclass);


--
-- TOC entry 4807 (class 2604 OID 16513)
-- Name: cable_segment_list id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_segment_list ALTER COLUMN id SET DEFAULT nextval('public.cable_segment_list_id_seq'::regclass);


--
-- TOC entry 4809 (class 2604 OID 16514)
-- Name: cable_types id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_types ALTER COLUMN id SET DEFAULT nextval('public.types_of_cables_id_seq'::regclass);


--
-- TOC entry 4810 (class 2604 OID 16515)
-- Name: conduit_catalog id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.conduit_catalog ALTER COLUMN id SET DEFAULT nextval('public.conduit_catalog_id_seq'::regclass);


--
-- TOC entry 4813 (class 2604 OID 16516)
-- Name: conduit_sizes id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.conduit_sizes ALTER COLUMN id SET DEFAULT nextval('public.conduit_sizes_id_seq'::regclass);


--
-- TOC entry 4814 (class 2604 OID 16517)
-- Name: conduit_types id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.conduit_types ALTER COLUMN id SET DEFAULT nextval('public.cunduit_types_id_seq'::regclass);


--
-- TOC entry 4815 (class 2604 OID 16518)
-- Name: fastener_catalog id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.fastener_catalog ALTER COLUMN id SET DEFAULT nextval('public.fastener_catalog_id_seq'::regclass);


--
-- TOC entry 4818 (class 2604 OID 16519)
-- Name: manufacturers id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.manufacturers ALTER COLUMN id SET DEFAULT nextval('public.manufacturers_id_seq'::regclass);


--
-- TOC entry 4816 (class 2604 OID 16520)
-- Name: materials_registry id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.materials_registry ALTER COLUMN id SET DEFAULT nextval('public.materials_registry_id_seq'::regclass);


--
-- TOC entry 4819 (class 2604 OID 16521)
-- Name: project_available_materials id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.project_available_materials ALTER COLUMN id SET DEFAULT nextval('public.project_available_materials_id_seq'::regclass);


--
-- TOC entry 4817 (class 2604 OID 16522)
-- Name: project_materials id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.project_materials ALTER COLUMN id SET DEFAULT nextval('public.project_materials_id_seq'::regclass);


--
-- TOC entry 4820 (class 2604 OID 16523)
-- Name: projects id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.projects ALTER COLUMN id SET DEFAULT nextval('public.project_id_seq'::regclass);


--
-- TOC entry 4821 (class 2604 OID 16524)
-- Name: route_segments id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.route_segments ALTER COLUMN id SET DEFAULT nextval('public.route_segments_id_seq'::regclass);


--
-- TOC entry 4822 (class 2604 OID 16525)
-- Name: units_of_measure id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.units_of_measure ALTER COLUMN id SET DEFAULT nextval('public.units_of_measure_id_seq'::regclass);


--
-- TOC entry 4823 (class 2604 OID 16526)
-- Name: work_objects id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.work_objects ALTER COLUMN id SET DEFAULT nextval('public.work_object_id_seq'::regclass);


--
-- TOC entry 4843 (class 2606 OID 16528)
-- Name: cable_catalog cable_catalog_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_catalog
    ADD CONSTRAINT cable_catalog_pkey PRIMARY KEY (id);


--
-- TOC entry 4845 (class 2606 OID 16530)
-- Name: cable_catalog cable_catalog_sku_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_catalog
    ADD CONSTRAINT cable_catalog_sku_key UNIQUE (sku);


--
-- TOC entry 4849 (class 2606 OID 16532)
-- Name: cable_list cable_list_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_list
    ADD CONSTRAINT cable_list_pkey PRIMARY KEY (id);


--
-- TOC entry 4851 (class 2606 OID 16534)
-- Name: cable_properties cable_properties_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_properties
    ADD CONSTRAINT cable_properties_pkey PRIMARY KEY (id);


--
-- TOC entry 4855 (class 2606 OID 16536)
-- Name: cable_segment_list cable_segment_list_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_segment_list
    ADD CONSTRAINT cable_segment_list_pkey PRIMARY KEY (id);


--
-- TOC entry 4861 (class 2606 OID 16538)
-- Name: conduit_catalog conduit_catalog_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.conduit_catalog
    ADD CONSTRAINT conduit_catalog_pkey PRIMARY KEY (id);


--
-- TOC entry 4863 (class 2606 OID 16540)
-- Name: conduit_catalog conduit_catalog_sku_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.conduit_catalog
    ADD CONSTRAINT conduit_catalog_sku_key UNIQUE (sku);


--
-- TOC entry 4867 (class 2606 OID 16542)
-- Name: conduit_sizes conduit_sizes_conduit_size_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.conduit_sizes
    ADD CONSTRAINT conduit_sizes_conduit_size_key UNIQUE (conduit_size);


--
-- TOC entry 4869 (class 2606 OID 16544)
-- Name: conduit_sizes conduit_sizes_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.conduit_sizes
    ADD CONSTRAINT conduit_sizes_pkey PRIMARY KEY (id);


--
-- TOC entry 4871 (class 2606 OID 16546)
-- Name: conduit_types cunduit_types_conduit_type_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.conduit_types
    ADD CONSTRAINT cunduit_types_conduit_type_key UNIQUE (conduit_type);


--
-- TOC entry 4873 (class 2606 OID 16548)
-- Name: conduit_types cunduit_types_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.conduit_types
    ADD CONSTRAINT cunduit_types_pkey PRIMARY KEY (id);


--
-- TOC entry 4875 (class 2606 OID 16550)
-- Name: fastener_catalog fastener_catalog_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.fastener_catalog
    ADD CONSTRAINT fastener_catalog_pkey PRIMARY KEY (id);


--
-- TOC entry 4877 (class 2606 OID 16552)
-- Name: fastener_catalog fastener_catalog_sku_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.fastener_catalog
    ADD CONSTRAINT fastener_catalog_sku_key UNIQUE (sku);


--
-- TOC entry 4887 (class 2606 OID 16554)
-- Name: manufacturers manufacturers_manufacturer_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.manufacturers
    ADD CONSTRAINT manufacturers_manufacturer_key UNIQUE (manufacturer);


--
-- TOC entry 4889 (class 2606 OID 16556)
-- Name: manufacturers manufacturers_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.manufacturers
    ADD CONSTRAINT manufacturers_pkey PRIMARY KEY (id);


--
-- TOC entry 4891 (class 2606 OID 16558)
-- Name: material_types material_types_name_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.material_types
    ADD CONSTRAINT material_types_name_key UNIQUE (type_name);


--
-- TOC entry 4893 (class 2606 OID 16560)
-- Name: material_types material_types_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.material_types
    ADD CONSTRAINT material_types_pkey PRIMARY KEY (code);


--
-- TOC entry 4881 (class 2606 OID 16562)
-- Name: materials_registry materials_registry_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.materials_registry
    ADD CONSTRAINT materials_registry_pkey PRIMARY KEY (id);


--
-- TOC entry 4895 (class 2606 OID 16564)
-- Name: project_available_materials project_available_materials_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.project_available_materials
    ADD CONSTRAINT project_available_materials_pkey PRIMARY KEY (id);


--
-- TOC entry 4885 (class 2606 OID 16566)
-- Name: project_materials project_materials_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.project_materials
    ADD CONSTRAINT project_materials_pkey PRIMARY KEY (id);


--
-- TOC entry 4897 (class 2606 OID 16568)
-- Name: projects project_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.projects
    ADD CONSTRAINT project_pkey PRIMARY KEY (id);


--
-- TOC entry 4899 (class 2606 OID 16570)
-- Name: project_settings project_settings_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.project_settings
    ADD CONSTRAINT project_settings_pkey PRIMARY KEY (id_project, key_parameter);


--
-- TOC entry 4901 (class 2606 OID 16572)
-- Name: route_segments route_segments_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.route_segments
    ADD CONSTRAINT route_segments_pkey PRIMARY KEY (id);


--
-- TOC entry 4903 (class 2606 OID 16574)
-- Name: route_segments route_segments_revit_guid_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.route_segments
    ADD CONSTRAINT route_segments_revit_guid_key UNIQUE (revit_guid);


--
-- TOC entry 4905 (class 2606 OID 16576)
-- Name: settings_metadata settings_metadata_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.settings_metadata
    ADD CONSTRAINT settings_metadata_pkey PRIMARY KEY (key_parameter);


--
-- TOC entry 4857 (class 2606 OID 16578)
-- Name: cable_types types_of_cables_cable_type_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_types
    ADD CONSTRAINT types_of_cables_cable_type_key UNIQUE (cable_type);


--
-- TOC entry 4859 (class 2606 OID 16580)
-- Name: cable_types types_of_cables_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_types
    ADD CONSTRAINT types_of_cables_pkey PRIMARY KEY (id);


--
-- TOC entry 4847 (class 2606 OID 16582)
-- Name: cable_catalog unique_cable; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_catalog
    ADD CONSTRAINT unique_cable UNIQUE (manufacturer_id, cable_type_id, cable_properties_id, outer_diameter_mm);


--
-- TOC entry 4853 (class 2606 OID 16584)
-- Name: cable_properties unique_cable_properties; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_properties
    ADD CONSTRAINT unique_cable_properties UNIQUE (pair_count, core_count, cross_section);


--
-- TOC entry 4865 (class 2606 OID 16586)
-- Name: conduit_catalog unique_conduit; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.conduit_catalog
    ADD CONSTRAINT unique_conduit UNIQUE (manufacturer_id, conduit_type_id, conduit_size_id, outer_diameter_mm, inner_diameter_mm);


--
-- TOC entry 4879 (class 2606 OID 16588)
-- Name: fastener_catalog unique_fasteners; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.fastener_catalog
    ADD CONSTRAINT unique_fasteners UNIQUE (manufacturer_id, min_diameter, max_diameter, name_material, package_quantity);


--
-- TOC entry 4883 (class 2606 OID 16590)
-- Name: materials_registry unique_registry_material; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.materials_registry
    ADD CONSTRAINT unique_registry_material UNIQUE (id, material_type);


--
-- TOC entry 4907 (class 2606 OID 16592)
-- Name: units_of_measure unique_unit_of_measure; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.units_of_measure
    ADD CONSTRAINT unique_unit_of_measure UNIQUE (abbreviatation, full_name);


--
-- TOC entry 4909 (class 2606 OID 16594)
-- Name: units_of_measure units_of_measure_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.units_of_measure
    ADD CONSTRAINT units_of_measure_pkey PRIMARY KEY (id);


--
-- TOC entry 4911 (class 2606 OID 16596)
-- Name: work_objects work_object_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.work_objects
    ADD CONSTRAINT work_object_pkey PRIMARY KEY (id);


--
-- TOC entry 4945 (class 2620 OID 16597)
-- Name: cable_catalog trg_populate_cable_name; Type: TRIGGER; Schema: public; Owner: postgres
--

CREATE TRIGGER trg_populate_cable_name BEFORE INSERT OR UPDATE ON public.cable_catalog FOR EACH ROW EXECUTE FUNCTION public.generate_cable_name();


--
-- TOC entry 4947 (class 2620 OID 16598)
-- Name: conduit_catalog trg_populate_conduit_name; Type: TRIGGER; Schema: public; Owner: postgres
--

CREATE TRIGGER trg_populate_conduit_name BEFORE INSERT OR UPDATE ON public.conduit_catalog FOR EACH ROW EXECUTE FUNCTION public.generate_conduit_name();


--
-- TOC entry 4946 (class 2620 OID 16599)
-- Name: cable_catalog trigger_auto_registry_cable; Type: TRIGGER; Schema: public; Owner: postgres
--

CREATE TRIGGER trigger_auto_registry_cable BEFORE INSERT ON public.cable_catalog FOR EACH ROW EXECUTE FUNCTION public.function_sync_cable_to_registry();


--
-- TOC entry 4948 (class 2620 OID 16600)
-- Name: conduit_catalog trigger_auto_registry_conduit; Type: TRIGGER; Schema: public; Owner: postgres
--

CREATE TRIGGER trigger_auto_registry_conduit BEFORE INSERT ON public.conduit_catalog FOR EACH ROW EXECUTE FUNCTION public.function_sync_conduit_to_registry();


--
-- TOC entry 4949 (class 2620 OID 16601)
-- Name: fastener_catalog trigger_auto_registry_fastener; Type: TRIGGER; Schema: public; Owner: postgres
--

CREATE TRIGGER trigger_auto_registry_fastener BEFORE INSERT ON public.fastener_catalog FOR EACH ROW EXECUTE FUNCTION public.function_sync_fastener_to_registry();


--
-- TOC entry 4920 (class 2606 OID 16602)
-- Name: cable_segment_list available_fasteners_route_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_segment_list
    ADD CONSTRAINT available_fasteners_route_id_fkey FOREIGN KEY (project_available_fasteners_route_id) REFERENCES public.project_available_materials(id);


--
-- TOC entry 4921 (class 2606 OID 16607)
-- Name: cable_segment_list available_route_material_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_segment_list
    ADD CONSTRAINT available_route_material_id_fkey FOREIGN KEY (project_available_route_material_id) REFERENCES public.project_available_materials(id);


--
-- TOC entry 4912 (class 2606 OID 16612)
-- Name: cable_catalog cable_catalog_cable_properties_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_catalog
    ADD CONSTRAINT cable_catalog_cable_properties_id_fkey FOREIGN KEY (cable_properties_id) REFERENCES public.cable_properties(id);


--
-- TOC entry 4913 (class 2606 OID 16617)
-- Name: cable_catalog cable_catalog_cable_type_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_catalog
    ADD CONSTRAINT cable_catalog_cable_type_id_fkey FOREIGN KEY (cable_type_id) REFERENCES public.cable_types(id);


--
-- TOC entry 4914 (class 2606 OID 16622)
-- Name: cable_catalog cable_catalog_id_unit_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_catalog
    ADD CONSTRAINT cable_catalog_id_unit_fkey FOREIGN KEY (id_unit) REFERENCES public.units_of_measure(id);


--
-- TOC entry 4915 (class 2606 OID 16627)
-- Name: cable_catalog cable_catalog_manufacturer_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_catalog
    ADD CONSTRAINT cable_catalog_manufacturer_id_fkey FOREIGN KEY (manufacturer_id) REFERENCES public.manufacturers(id);


--
-- TOC entry 4917 (class 2606 OID 16632)
-- Name: cable_list cable_list_id_available_material_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_list
    ADD CONSTRAINT cable_list_id_available_material_fkey FOREIGN KEY (id_available_material) REFERENCES public.project_available_materials(id);


--
-- TOC entry 4918 (class 2606 OID 16637)
-- Name: cable_list cable_list_id_project_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_list
    ADD CONSTRAINT cable_list_id_project_fkey FOREIGN KEY (id_project) REFERENCES public.projects(id);


--
-- TOC entry 4919 (class 2606 OID 16642)
-- Name: cable_list cable_list_id_project_material_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_list
    ADD CONSTRAINT cable_list_id_project_material_fkey FOREIGN KEY (id_project_material_cable) REFERENCES public.project_materials(id);


--
-- TOC entry 4922 (class 2606 OID 16769)
-- Name: cable_segment_list cable_segment_list_cable_tag_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_segment_list
    ADD CONSTRAINT cable_segment_list_cable_tag_id_fkey FOREIGN KEY (cable_tag_id) REFERENCES public.cable_list(id) ON DELETE CASCADE;


--
-- TOC entry 4925 (class 2606 OID 16652)
-- Name: conduit_catalog conduit_catalog_conduit_size_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.conduit_catalog
    ADD CONSTRAINT conduit_catalog_conduit_size_id_fkey FOREIGN KEY (conduit_size_id) REFERENCES public.conduit_sizes(id);


--
-- TOC entry 4926 (class 2606 OID 16657)
-- Name: conduit_catalog conduit_catalog_conduit_type_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.conduit_catalog
    ADD CONSTRAINT conduit_catalog_conduit_type_id_fkey FOREIGN KEY (conduit_type_id) REFERENCES public.conduit_types(id);


--
-- TOC entry 4927 (class 2606 OID 16662)
-- Name: conduit_catalog conduit_catalog_id_unit_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.conduit_catalog
    ADD CONSTRAINT conduit_catalog_id_unit_fkey FOREIGN KEY (id_unit) REFERENCES public.units_of_measure(id);


--
-- TOC entry 4928 (class 2606 OID 16667)
-- Name: conduit_catalog conduit_catalog_manufacturer_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.conduit_catalog
    ADD CONSTRAINT conduit_catalog_manufacturer_id_fkey FOREIGN KEY (manufacturer_id) REFERENCES public.manufacturers(id);


--
-- TOC entry 4930 (class 2606 OID 16672)
-- Name: fastener_catalog fastener_catalog_id_registry_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.fastener_catalog
    ADD CONSTRAINT fastener_catalog_id_registry_fkey FOREIGN KEY (id_registry) REFERENCES public.materials_registry(id);


--
-- TOC entry 4931 (class 2606 OID 16677)
-- Name: fastener_catalog fastener_catalog_id_unit_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.fastener_catalog
    ADD CONSTRAINT fastener_catalog_id_unit_fkey FOREIGN KEY (id_unit) REFERENCES public.units_of_measure(id);


--
-- TOC entry 4932 (class 2606 OID 16682)
-- Name: fastener_catalog fastener_catalog_manufacturer_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.fastener_catalog
    ADD CONSTRAINT fastener_catalog_manufacturer_id_fkey FOREIGN KEY (manufacturer_id) REFERENCES public.manufacturers(id);


--
-- TOC entry 4933 (class 2606 OID 16687)
-- Name: fastener_catalog fastener_catalog_material_type_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.fastener_catalog
    ADD CONSTRAINT fastener_catalog_material_type_fkey FOREIGN KEY (material_type) REFERENCES public.material_types(code);


--
-- TOC entry 4916 (class 2606 OID 16692)
-- Name: cable_catalog fk_cable_catalog_registry; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_catalog
    ADD CONSTRAINT fk_cable_catalog_registry FOREIGN KEY (id_registry, material_type) REFERENCES public.materials_registry(id, material_type) ON DELETE CASCADE;


--
-- TOC entry 4929 (class 2606 OID 16697)
-- Name: conduit_catalog fk_conduit_catalog_registry; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.conduit_catalog
    ADD CONSTRAINT fk_conduit_catalog_registry FOREIGN KEY (id_registry, material_type) REFERENCES public.materials_registry(id, material_type) ON DELETE CASCADE;


--
-- TOC entry 4934 (class 2606 OID 16702)
-- Name: materials_registry materials_registry_material_type_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.materials_registry
    ADD CONSTRAINT materials_registry_material_type_fkey FOREIGN KEY (material_type) REFERENCES public.material_types(code);


--
-- TOC entry 4935 (class 2606 OID 16707)
-- Name: materials_registry materials_registry_unit_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.materials_registry
    ADD CONSTRAINT materials_registry_unit_fkey FOREIGN KEY (unit) REFERENCES public.units_of_measure(id);


--
-- TOC entry 4923 (class 2606 OID 16712)
-- Name: cable_segment_list proj_fasteners_route_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_segment_list
    ADD CONSTRAINT proj_fasteners_route_id_fkey FOREIGN KEY (fasteners_route_id) REFERENCES public.project_materials(id);


--
-- TOC entry 4924 (class 2606 OID 16717)
-- Name: cable_segment_list proj_route_material_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cable_segment_list
    ADD CONSTRAINT proj_route_material_id_fkey FOREIGN KEY (route_material_id) REFERENCES public.project_materials(id);


--
-- TOC entry 4940 (class 2606 OID 16722)
-- Name: project_available_materials project_available_materials_id_materials_registry_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.project_available_materials
    ADD CONSTRAINT project_available_materials_id_materials_registry_fkey FOREIGN KEY (id_materials_registry) REFERENCES public.materials_registry(id) ON DELETE RESTRICT;


--
-- TOC entry 4941 (class 2606 OID 16727)
-- Name: project_available_materials project_available_materials_id_project_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.project_available_materials
    ADD CONSTRAINT project_available_materials_id_project_fkey FOREIGN KEY (id_project) REFERENCES public.projects(id) ON DELETE CASCADE;


--
-- TOC entry 4942 (class 2606 OID 16732)
-- Name: projects project_id_work_object_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.projects
    ADD CONSTRAINT project_id_work_object_fkey FOREIGN KEY (id_work_object) REFERENCES public.work_objects(id);


--
-- TOC entry 4936 (class 2606 OID 16737)
-- Name: project_materials project_materials_id_cable_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.project_materials
    ADD CONSTRAINT project_materials_id_cable_fkey FOREIGN KEY (id_cable) REFERENCES public.cable_list(id) ON DELETE CASCADE;


--
-- TOC entry 4937 (class 2606 OID 16742)
-- Name: project_materials project_materials_id_cable_segment_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.project_materials
    ADD CONSTRAINT project_materials_id_cable_segment_fkey FOREIGN KEY (id_cable_segment) REFERENCES public.cable_segment_list(id) ON DELETE CASCADE;


--
-- TOC entry 4938 (class 2606 OID 16747)
-- Name: project_materials project_materials_id_materials_registry_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.project_materials
    ADD CONSTRAINT project_materials_id_materials_registry_fkey FOREIGN KEY (id_materials_registry) REFERENCES public.materials_registry(id);


--
-- TOC entry 4939 (class 2606 OID 16752)
-- Name: project_materials project_materials_id_project_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.project_materials
    ADD CONSTRAINT project_materials_id_project_fkey FOREIGN KEY (id_project) REFERENCES public.projects(id) ON DELETE CASCADE;


--
-- TOC entry 4943 (class 2606 OID 16757)
-- Name: project_settings project_settings_id_project_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.project_settings
    ADD CONSTRAINT project_settings_id_project_fkey FOREIGN KEY (id_project) REFERENCES public.projects(id) ON DELETE CASCADE;


--
-- TOC entry 4944 (class 2606 OID 16762)
-- Name: project_settings project_settings_key_parameter_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.project_settings
    ADD CONSTRAINT project_settings_key_parameter_fkey FOREIGN KEY (key_parameter) REFERENCES public.settings_metadata(key_parameter);


-- Completed on 2026-10-13 11:56:32

--
-- PostgreSQL database dump complete
--

